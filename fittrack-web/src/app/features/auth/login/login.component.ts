import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { BrandLogoComponent } from '../../../shared/components/brand-logo/brand-logo.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, BrandLogoComponent],
  templateUrl: './login.component.html'
})
export class LoginComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly isLoading = signal(false);
  readonly submitted = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly showPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  ngOnInit(): void {
    const stateMessage = (history.state as { successMessage?: string } | undefined)?.successMessage;
    if (typeof stateMessage === 'string' && stateMessage.length > 0) {
      this.successMessage.set(stateMessage);
      return;
    }

    const queryParams = this.route.snapshot.queryParamMap;
    if (queryParams.get('reset') === 'true') {
      this.successMessage.set('Password reset successful. Please log in with your new password.');
    } else if (queryParams.get('registered') === 'true') {
      this.successMessage.set('Account created successfully. Please sign in.');
    }
  }

  get emailControl() {
    return this.form.controls.email;
  }

  get passwordControl() {
    return this.form.controls.password;
  }

  hasFieldError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || this.submitted());
  }

  togglePasswordVisibility(): void {
    this.showPassword.update((visible) => !visible);
  }

  onSubmit(): void {
    this.submitted.set(true);
    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    const { email, password } = this.form.getRawValue();

    this.authService
      .login({
        email: email.trim(),
        password
      })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: () => {
          void this.router.navigate(['/dashboard']);
        },
        error: (error: HttpErrorResponse) => {
          const backendMessage =
            typeof error.error?.message === 'string' ? error.error.message : null;

          if (error.status === 401) {
            this.errorMessage.set(backendMessage ?? 'Invalid email or password');
            return;
          }

          this.errorMessage.set(
            backendMessage ?? 'Unable to sign in. Please try again.'
          );
        }
      });
  }
}
