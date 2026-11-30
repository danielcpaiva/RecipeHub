import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { readApiError } from '../../services/api-error';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
})
export class Login {
  private readonly formBuilder = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  private readonly route = inject(ActivatedRoute);

  readonly registered = this.route.snapshot.queryParamMap.get('registered') === 'true';
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal(
    this.route.snapshot.queryParamMap.get('blocked') === 'true' ? 'Your account is blocked' : '',
  );

  readonly form = this.formBuilder.nonNullable.group({
    username: ['', Validators.required],
    password: ['', Validators.required],
  });

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isSubmitting()) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');

    const values = this.form.getRawValue();

    this.authService.login(values.username, values.password).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.form.controls.password.reset();
        void this.router.navigateByUrl('/');
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        const detail = readApiError(error, '');
        this.errorMessage.set(
          detail.toLowerCase().includes('blocked') ? 'Your account is blocked' : 'Invalid credentials',
        );
      },
    });
  }
}
