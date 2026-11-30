import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '../../services/auth';
import { createAuthDouble } from '../../testing/auth-double';
import { activatedRouteDouble } from '../../testing/route-double';
import { Login } from './login';

describe('Login', () => {
  async function setup(query: Record<string, string> = {}) {
    const auth = createAuthDouble();
    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: auth },
        {
          provide: ActivatedRoute,
          useValue: activatedRouteDouble({}, query),
        },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(Login);
    fixture.detectChanges();
    return { fixture, auth, router: TestBed.inject(Router) };
  }

  it('does not call the API when the form is empty', async () => {
    const { fixture, auth } = await setup();

    fixture.componentInstance.submit();
    fixture.detectChanges();

    expect(auth.login).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Enter your username.');
  });

  it('welcomes a newly registered person', async () => {
    const { fixture } = await setup({ registered: 'true' });

    expect(fixture.nativeElement.textContent).toContain('Account created. Sign in with your new details.');
  });

  it('sends the credentials and opens the catalog', async () => {
    const { fixture, auth, router } = await setup();
    auth.login.mockReturnValue(of({ accessToken: 'token', expiresAtUtc: '2099-01-01T00:00:00Z', user: {} }));
    const navigate = vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    fixture.componentInstance.form.setValue({ username: ' ana ', password: 'Password123!' });

    fixture.componentInstance.submit();
    await fixture.whenStable();

    expect(auth.login).toHaveBeenCalledWith(' ana ', 'Password123!');
    expect(navigate).toHaveBeenCalledWith('/');
  });

  it('shows an error when the credentials are rejected', async () => {
    const { fixture, auth } = await setup();
    auth.login.mockReturnValue(throwError(() => new Error('denied')));
    fixture.componentInstance.form.setValue({ username: 'ana', password: 'wrong' });

    fixture.componentInstance.submit();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Invalid credentials');
  });

  it('tells a blocked account why sign-in failed', async () => {
    const { fixture, auth } = await setup();
    auth.login.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 401, error: { detail: 'User is blocked.' } })),
    );
    fixture.componentInstance.form.setValue({ username: 'ana', password: 'Password1!' });

    fixture.componentInstance.submit();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Your account is blocked');
  });

  it('shows the blocked message when the session was rejected', async () => {
    const { fixture } = await setup({ blocked: 'true' });

    expect(fixture.nativeElement.textContent).toContain('Your account is blocked');
  });
});
