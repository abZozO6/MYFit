import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BrandLogoComponent } from '../../../shared/components/brand-logo/brand-logo.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterLink, BrandLogoComponent],
  template: `
    <main class="auth-shell">
      <section class="auth-card">
        <header class="auth-header">
          <app-brand-logo />
          <h1 class="auth-title">Welcome back</h1>
          <p class="auth-subtitle">Sign in to access your FitTrack dashboard</p>
        </header>
        <p class="auth-footer">
          Don't have an account? <a routerLink="/register">Create account</a>
        </p>
      </section>
    </main>
  `
})
export class LoginComponent {}
