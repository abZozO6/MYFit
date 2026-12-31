import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BrandLogoComponent } from '../../../shared/components/brand-logo/brand-logo.component';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [RouterLink, BrandLogoComponent],
  template: `
    <main class="auth-shell">
      <section class="auth-card">
        <header class="auth-header">
          <app-brand-logo />
          <h1 class="auth-title">Forgot password</h1>
          <p class="auth-subtitle">Enter your email to receive a password reset link</p>
        </header>
        <p class="auth-footer">
          Remembered your password? <a routerLink="/login">Back to sign in</a>
        </p>
      </section>
    </main>
  `
})
export class ForgotPasswordComponent {}
