import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-brand-logo',
  standalone: true,
  template: `
    <div class="brand-logo" [class.is-compact]="size === 'sm'">
      <span class="brand-icon" aria-hidden="true">
        <svg viewBox="0 0 32 32" fill="none" xmlns="http://www.w3.org/2000/svg">
          <rect x="2" y="2" width="28" height="28" rx="8" stroke="currentColor" stroke-width="2" />
          <path
            d="M6.5 16.5H10.5L13.2 10.5L17.4 21.5L20.5 14.5L22.5 16.5H25.5"
            stroke="currentColor"
            stroke-width="2.2"
            stroke-linecap="round"
            stroke-linejoin="round"
          />
        </svg>
      </span>
      <span class="brand-text">
        Fit<span class="brand-accent">Track</span>
      </span>
    </div>
  `,
  styles: [
    `
      .brand-logo {
        display: inline-flex;
        align-items: center;
        gap: 0.65rem;
        user-select: none;
      }

      .brand-icon {
        display: inline-flex;
        width: 2.25rem;
        height: 2.25rem;
        color: var(--accent-primary, #06b6d4);
      }

      .brand-icon svg {
        width: 100%;
        height: 100%;
      }

      .brand-text {
        font-size: 1.5rem;
        font-weight: 800;
        letter-spacing: -0.03em;
        color: var(--text-primary, #f8fafc);
      }

      .brand-accent {
        color: var(--accent-primary, #06b6d4);
      }

      .brand-logo.is-compact .brand-icon {
        width: 1.75rem;
        height: 1.75rem;
      }

      .brand-logo.is-compact .brand-text {
        font-size: 1.25rem;
      }
    `
  ]
})
export class BrandLogoComponent {
  @Input() size: 'sm' | 'md' = 'md';
}
