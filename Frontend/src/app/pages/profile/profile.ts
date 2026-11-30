import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { matchesField, optionalPassword } from '../../validators/account';
import { readApiError } from '../../services/api-error';
import { AuthService } from '../../services/auth';
import { UserService } from '../../services/user';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule],
  templateUrl: './profile.html',
})
export class Profile implements OnInit {
  private readonly usersApi = inject(UserService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly auth = inject(AuthService);

  readonly fullName = signal('');
  readonly errorMessage = signal('');
  readonly saved = signal(false);
  readonly isSubmitting = signal(false);

  readonly form = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(80)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(120)]],
    password: ['', optionalPassword],
    confirmPassword: ['', matchesField('password')],
  });

  ngOnInit(): void {
    const user = this.auth.user();
    if (user === null) {
      return;
    }

    this.form.controls.password.valueChanges.subscribe(() => {
      this.form.controls.confirmPassword.updateValueAndValidity();
    });

    this.usersApi.getById(user.id).subscribe({
      next: (account) => {
        this.fullName.set(account.name);
        this.form.patchValue({ name: account.name, email: account.email });
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load your profile.')),
    });
  }

  save(): void {
    const user = this.auth.user();
    this.form.markAllAsTouched();
    const password = this.form.controls.password.value;
    const confirm = this.form.controls.confirmPassword.value;
    if (password.length > 0 && password !== confirm) {
      this.form.controls.confirmPassword.setErrors({ mismatch: true });
    }
    if (user === null || this.form.invalid || this.isSubmitting()) {
      return;
    }

    this.isSubmitting.set(true);
    this.saved.set(false);
    this.errorMessage.set('');

    this.usersApi
      .update(user.id, {
        name: this.form.controls.name.value.trim(),
        email: this.form.controls.email.value.trim(),
        ...(password.length > 0 ? { password } : {}),
      })
      .subscribe({
        next: () => {
          const name = this.form.controls.name.value.trim();
          this.fullName.set(name);
          this.auth.updateFullName(name);
          this.form.controls.password.reset('');
          this.form.controls.confirmPassword.reset('');
          this.isSubmitting.set(false);
          this.saved.set(true);
        },
        error: (error: unknown) => {
          this.isSubmitting.set(false);
          this.errorMessage.set(readApiError(error, 'Could not update your profile.'));
        },
      });
  }
}
