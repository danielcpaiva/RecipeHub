import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '../../services/auth';
import { createAuthDouble } from '../../testing/auth-double';
import { Register } from './register';

describe('Register', () => {
  async function setup() {
    const auth = createAuthDouble();
    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }],
    }).compileComponents();

    const fixture = TestBed.createComponent(Register);
    fixture.detectChanges();
    return { fixture, auth, router: TestBed.inject(Router) };
  }

  it('keeps an incomplete form from creating an account', async () => {
    const { fixture, auth } = await setup();

    fixture.componentInstance.submit();

    expect(auth.register).not.toHaveBeenCalled();
    expect(fixture.componentInstance.form.controls.name.touched).toBe(true);
  });

  it('registers and sends the person to sign in', async () => {
    const { fixture, auth, router } = await setup();
    auth.register.mockReturnValue(of({ id: 9 }));
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture.componentInstance.form.setValue({
      name: 'Ana Silva',
      email: 'ana@recipehub.local',
      username: 'ana',
      password: 'Password123!',
    });

    fixture.componentInstance.submit();
    await fixture.whenStable();

    expect(auth.register).toHaveBeenCalledWith('Ana Silva', 'ana@recipehub.local', 'ana', 'Password123!');
    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { registered: true } });
  });

  it('shows the server message when registration is rejected', async () => {
    const { fixture, auth } = await setup();
    auth.register.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 400, error: { detail: 'Email is already in use.' } })),
    );
    fixture.componentInstance.form.setValue({
      name: 'Ana Silva',
      email: 'ana@recipehub.local',
      username: 'ana',
      password: 'Password123!',
    });

    fixture.componentInstance.submit();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Email is already in use.');
  });
});
