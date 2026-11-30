import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from '../../services/auth';
import { administrator, createAuthDouble, member } from '../../testing/auth-double';
import { SiteHeader } from './site-header';

describe('SiteHeader', () => {
  async function setup(user: Parameters<typeof createAuthDouble>[0]) {
    const auth = createAuthDouble(user);
    await TestBed.configureTestingModule({
      imports: [SiteHeader],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }],
    }).compileComponents();

    const fixture = TestBed.createComponent(SiteHeader);
    fixture.detectChanges();
    return { fixture, auth };
  }

  it('shows sign in and register while nobody is signed in', async () => {
    const { fixture } = await setup(null);
    const text = fixture.nativeElement.textContent as string;

    expect(text).toContain('Sign in');
    expect(text).toContain('Register');
    expect(text).not.toContain('Profile');
  });

  it('names the personal area Profile and hides the back office from a member', async () => {
    const { fixture } = await setup(member);
    const text = fixture.nativeElement.textContent as string;

    expect(text).toContain('Profile');
    expect(text).toContain('My recipes');
    expect(text).not.toContain('Users');
    expect(text).not.toContain(member.fullName);
  });

  it('shows the back office links to an administrator', async () => {
    const { fixture } = await setup(administrator);
    const text = fixture.nativeElement.textContent as string;

    expect(text).toContain('Review');
    expect(text).toContain('Users');
    expect(text).toContain('Categories');
  });

  it('logs off through the auth service', async () => {
    const { fixture, auth } = await setup(member);
    const button = [...fixture.nativeElement.querySelectorAll('button')].find((element) =>
      (element.textContent ?? '').includes('Log off'),
    ) as HTMLButtonElement;

    button.click();

    expect(auth.logout).toHaveBeenCalledOnce();
  });
});
