import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AuthService } from '../../services/auth';
import { UserService } from '../../services/user';
import { createAuthDouble, member } from '../../testing/auth-double';
import { Profile } from './profile';

describe('Profile', () => {
  async function setup() {
    const auth = createAuthDouble(member);
    const usersApi = {
      getById: vi.fn().mockReturnValue(
        of({
          id: member.id,
          name: 'Ana Silva',
          email: 'ana@recipehub.local',
          username: 'ana',
          role: 'User',
          isBlocked: false,
        }),
      ),
      update: vi.fn().mockReturnValue(of(undefined)),
    };
    await TestBed.configureTestingModule({
      imports: [Profile],
      providers: [
        { provide: AuthService, useValue: auth },
        { provide: UserService, useValue: usersApi },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(Profile);
    fixture.detectChanges();
    return { fixture, auth, usersApi };
  }

  it('shows Signed in as and the full name, without the role', async () => {
    const { fixture } = await setup();
    const text = fixture.nativeElement.textContent as string;

    expect(text).toContain('Signed in as');
    expect(text).toContain('Ana Silva');
    expect(text).not.toContain('Role:');
  });

  it('saves the personal details and refreshes the displayed name', async () => {
    const { fixture, auth, usersApi } = await setup();
    fixture.componentInstance.form.patchValue({ name: 'Ana Martins', email: 'ana@recipehub.local' });

    fixture.componentInstance.save();
    fixture.detectChanges();

    expect(usersApi.update).toHaveBeenCalledWith(member.id, {
      name: 'Ana Martins',
      email: 'ana@recipehub.local',
    });
    expect(auth.updateFullName).toHaveBeenCalledWith('Ana Martins');
    expect(fixture.nativeElement.textContent).toContain('Ana Martins');
    expect(fixture.nativeElement.textContent).toContain('Profile saved.');
  });

  it('does not save when the new passwords do not match', async () => {
    const { fixture, usersApi } = await setup();
    fixture.componentInstance.form.patchValue({
      name: 'Ana Silva',
      email: 'ana@recipehub.local',
      password: 'Password123!',
      confirmPassword: 'Password123?',
    });

    fixture.componentInstance.save();

    expect(usersApi.update).not.toHaveBeenCalled();
    expect(fixture.componentInstance.form.controls.confirmPassword.hasError('mismatch')).toBe(true);
  });
});
