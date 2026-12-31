import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BrandLogoComponent } from '../../../shared/components/brand-logo/brand-logo.component';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [RouterLink, BrandLogoComponent],
  template: `
    <main class="auth-shell">
      <section class="auth-card">
        <header class="auth-header">
          <app-brand-logo />
          <h1 class="auth-title">Reset password</h1>
          <p class="auth-subtitle">Choose a new password for your FitTrack account</p>
        </header>
        <p class="auth-footer">
          <a routerLink="/login">Back to sign in</a>
        </p>
      </section>
    </main>
  `
})
export class ResetPasswordComponent {}
