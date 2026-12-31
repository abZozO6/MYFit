import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { BrandLogoComponent } from '../../../shared/components/brand-logo/brand-logo.component';

export const resetPasswordsMatchValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {
  const newPassword = control.get('newPassword')?.value as string | null;
  const confirmPassword = control.get('confirmPassword')?.value as string | null;

  if (!newPassword || !confirmPassword) {
    return null;
  }

  return newPassword === confirmPassword ? null : { passwordMismatch: true };
};

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, BrandLogoComponent],
  templateUrl: './reset-password.component.html'
})
export class ResetPasswordComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);

  readonly token = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly submitted = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly showForgotPasswordAction = signal(false);
  readonly showNewPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly form = this.fb.nonNullable.group(
    {
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]]
    },
    { validators: resetPasswordsMatchValidator }
  );

  ngOnInit(): void {
    const tokenParam = this.route.snapshot.queryParamMap.get('token')?.trim() ?? '';
    if (!tokenParam) {
      this.token.set(null);
      this.errorMessage.set(
        'Reset link is invalid or missing a token. Please request a new reset link.'
      );
      this.showForgotPasswordAction.set(true);
      return;
    }

    this.token.set(tokenParam);
  }

  get newPasswordControl() {
    return this.form.controls.newPassword;
  }

  get confirmPasswordControl() {
    return this.form.controls.confirmPassword;
  }

  hasFieldError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || this.submitted());
  }

  hasPasswordMismatchError(): boolean {
    return (
      this.form.hasError('passwordMismatch') &&
      (this.confirmPasswordControl.touched || this.submitted())
    );
  }

  toggleNewPasswordVisibility(): void {
    this.showNewPassword.update((visible) => !visible);
  }

  toggleConfirmPasswordVisibility(): void {
    this.showConfirmPassword.update((visible) => !visible);
  }

  onSubmit(): void {
    this.submitted.set(true);
    this.errorMessage.set(null);

    const activeToken = this.token();
    if (!activeToken) {
      this.errorMessage.set(
        'Reset link is invalid or missing a token. Please request a new reset link.'
      );
      this.showForgotPasswordAction.set(true);
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    const { newPassword, confirmPassword } = this.form.getRawValue();

    this.authService
      .resetPassword({
        token: activeToken,
        newPassword,
        confirmPassword
      })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: () => {
          void this.router.navigate(['/login'], {
            queryParams: { reset: 'true' },
            state: {
              successMessage:
                'Password reset successful. Please log in with your new password.'
            }
          });
        },
        error: (error: HttpErrorResponse) => {
          const backendMessage =
            typeof error.error?.message === 'string' ? error.error.message : null;

          if (error.status === 400) {
            this.errorMessage.set(
              backendMessage ?? 'Reset link is invalid or has expired.'
            );
            this.showForgotPasswordAction.set(true);
            return;
          }

          this.errorMessage.set(
            backendMessage ?? 'Unable to reset password. Please try again.'
          );
        }
      });
  }
}
