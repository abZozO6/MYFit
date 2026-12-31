import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { FitnessDashboardResponse } from '../../core/models/auth.models';
import { AuthService } from '../../core/services/auth.service';
import { FitnessDashboardService } from '../../core/services/fitness-dashboard.service';
import { BrandLogoComponent } from '../../shared/components/brand-logo/brand-logo.component';

interface ChartPoint {
  x: number;
  y: number;
  date: string;
  weightKg: number;
}

@Component({
  selector: 'app-fitness-dashboard',
  standalone: true,
  imports: [BrandLogoComponent],
  templateUrl: './fitness-dashboard.component.html',
  styleUrl: './fitness-dashboard.component.scss'
})
export class FitnessDashboardComponent implements OnInit {
  private readonly dashboardService = inject(FitnessDashboardService);
  private readonly authService = inject(AuthService);

  readonly isLoading = signal(true);
  readonly isLoggingOut = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly dashboardData = signal<FitnessDashboardResponse | null>(null);

  readonly goalProgressPercent = computed(() => {
    const percent = this.dashboardData()?.dailyActivity.dailyGoalPercent ?? 0;
    return Math.min(100, Math.max(0, percent));
  });

  readonly weightDeltaKg = computed(() => {
    const tracking = this.dashboardData()?.weightTracking;
    if (!tracking) {
      return 0;
    }
    return Number((tracking.currentWeightKg - tracking.targetWeightKg).toFixed(1));
  });

  readonly chartPoints = computed<ChartPoint[]>(() => {
    const history = this.dashboardData()?.weightTracking.history ?? [];
    if (history.length === 0) {
      return [];
    }

    const leftPad = 40;
    const rightPad = 20;
    const topPad = 18;
    const bottomPad = 28;
    const width = 460;
    const height = 180;
    const plotWidth = width - leftPad - rightPad;
    const plotHeight = height - topPad - bottomPad;

    const weights = history.map((h) => h.weightKg);
    const minWeight = Math.min(...weights) - 0.5;
    const maxWeight = Math.max(...weights) + 0.5;
    const range = Math.max(maxWeight - minWeight, 1);

    return history.map((entry, index) => {
      const x =
        history.length === 1
          ? leftPad + plotWidth / 2
          : leftPad + (index / (history.length - 1)) * plotWidth;
      const normalizedY = (entry.weightKg - minWeight) / range;
      const y = topPad + plotHeight - normalizedY * plotHeight;
      return {
        x: Number(x.toFixed(1)),
        y: Number(y.toFixed(1)),
        date: entry.date,
        weightKg: entry.weightKg
      };
    });
  });

  readonly chartLinePoints = computed(() =>
    this.chartPoints()
      .map((p) => `${p.x},${p.y}`)
      .join(' ')
  );

  readonly chartAreaPoints = computed(() => {
    const points = this.chartPoints();
    if (points.length === 0) {
      return '';
    }
    const baselineY = 152;
    const first = points[0];
    const last = points[points.length - 1];
    return `${first.x},${baselineY} ${this.chartLinePoints()} ${last.x},${baselineY}`;
  });

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.dashboardService
      .getDashboard()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (data) => {
          this.dashboardData.set(data);
        },
        error: (error: HttpErrorResponse) => {
          const backendMessage =
            typeof error.error?.message === 'string' ? error.error.message : null;
          this.errorMessage.set(
            backendMessage ?? 'Unable to load your fitness dashboard. Please try again.'
          );
        }
      });
  }

  logout(): void {
    this.isLoggingOut.set(true);
    this.authService
      .logout()
      .pipe(finalize(() => this.isLoggingOut.set(false)))
      .subscribe();
  }
}
