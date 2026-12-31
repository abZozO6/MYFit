import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BrandLogoComponent } from '../../../shared/components/brand-logo/brand-logo.component';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [RouterLink, BrandLogoComponent],
  template: `
    <main class="auth-shell">
      <section class="auth-card">
        <header class="auth-header">
          <app-brand-logo />
          <h1 class="auth-title">Create your account</h1>
          <p class="auth-subtitle">Start tracking workouts and goals with FitTrack</p>
        </header>
        <p class="auth-footer">
          Already have an account? <a routerLink="/login">Sign in</a>
        </p>
      </section>
    </main>
  `
})
export class RegisterComponent {}
