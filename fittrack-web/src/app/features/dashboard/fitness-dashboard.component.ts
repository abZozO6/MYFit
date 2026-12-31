import { Component } from '@angular/core';
import { BrandLogoComponent } from '../../shared/components/brand-logo/brand-logo.component';

@Component({
  selector: 'app-fitness-dashboard',
  standalone: true,
  imports: [BrandLogoComponent],
  template: `
    <main class="container" style="padding-top: 2rem; padding-bottom: 2rem;">
      <section class="surface-card">
        <app-brand-logo size="sm" />
        <h1 style="margin: 1rem 0 0.5rem;">Fitness Dashboard</h1>
        <p style="margin: 0; color: var(--text-muted);">
          Your personalized FitTrack metrics will appear here.
        </p>
      </section>
    </main>
  `
})
export class FitnessDashboardComponent {}
