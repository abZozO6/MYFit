import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Subject, of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { FitnessDashboardResponse } from '../../core/models/auth.models';
import { AuthService } from '../../core/services/auth.service';
import { FitnessDashboardService } from '../../core/services/fitness-dashboard.service';
import { FitnessDashboardComponent } from './fitness-dashboard.component';

describe('FitnessDashboardComponent', () => {
  let getDashboardSpy: ReturnType<typeof vi.fn>;
  let logoutSpy: ReturnType<typeof vi.fn>;

  const sampleDashboard: FitnessDashboardResponse = {
    fullName: 'Taylor Brooks',
    dailyActivity: {
      steps: 9120,
      caloriesBurned: 615,
      activeMinutes: 58,
      dailyGoalPercent: 91
    },
    workoutPlans: [
      {
        id: 1,
        title: 'Upper Body Strength',
        focusArea: 'Chest & Shoulders',
        durationMinutes: 45,
        completed: true
      },
      {
        id: 2,
        title: 'HIIT Cardio Burn',
        focusArea: 'Endurance',
        durationMinutes: 30,
        completed: false
      }
    ],
    weightTracking: {
      currentWeightKg: 75.5,
      targetWeightKg: 73.0,
      history: [
        { date: '2026-12-10', weightKg: 77.0 },
        { date: '2026-12-20', weightKg: 76.2 },
        { date: '2026-12-31', weightKg: 75.5 }
      ]
    },
    exerciseHistory: [
      {
        date: '2026-12-31',
        exerciseName: 'Upper Body Strength',
        durationMinutes: 45,
        caloriesBurned: 340
      },
      {
        date: '2026-12-30',
        exerciseName: '5K Tempo Run',
        durationMinutes: 27,
        caloriesBurned: 295
      }
    ]
  };

  beforeEach(async () => {
    getDashboardSpy = vi.fn();
    logoutSpy = vi.fn().mockReturnValue(of({ message: 'Logged out successfully.' }));

    await TestBed.configureTestingModule({
      imports: [FitnessDashboardComponent],
      providers: [
        {
          provide: FitnessDashboardService,
          useValue: { getDashboard: getDashboardSpy }
        },
        {
          provide: AuthService,
          useValue: { logout: logoutSpy }
        }
      ]
    }).compileComponents();
  });

  it('should show loading skeleton while fetching dashboard data', () => {
    const pending$ = new Subject<FitnessDashboardResponse>();
    getDashboardSpy.mockReturnValue(pending$.asObservable());

    const fixture = TestBed.createComponent(FitnessDashboardComponent);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('[data-testid="dashboard-loading"]')).not.toBeNull();
    expect(compiled.querySelector('[data-testid="section-daily-activity"]')).toBeNull();

    pending$.next(sampleDashboard);
    pending$.complete();
    fixture.detectChanges();

    expect(compiled.querySelector('[data-testid="dashboard-loading"]')).toBeNull();
    expect(compiled.querySelector('[data-testid="section-daily-activity"]')).not.toBeNull();
  });

  it('should fetch data on init and display authenticated user fullName and all 4 fitness sections', () => {
    getDashboardSpy.mockReturnValue(of(sampleDashboard));

    const fixture = TestBed.createComponent(FitnessDashboardComponent);
    fixture.detectChanges();

    expect(getDashboardSpy).toHaveBeenCalledTimes(1);

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('[data-testid="welcome-user"]')?.textContent).toContain(
      'Welcome, Taylor Brooks'
    );

    const dailySection = compiled.querySelector('[data-testid="section-daily-activity"]') as HTMLElement;
    expect(dailySection).not.toBeNull();
    expect(dailySection.textContent).toContain('9,120');
    expect(dailySection.textContent).toContain('615 kcal');
    expect(dailySection.textContent).toContain('58 min');
    expect(dailySection.textContent).toContain('91%');

    const weightSection = compiled.querySelector('[data-testid="section-weight-tracking"]') as HTMLElement;
    expect(weightSection).not.toBeNull();
    expect(weightSection.textContent).toContain('75.5 kg');
    expect(weightSection.textContent).toContain('73 kg');
    expect(weightSection.querySelector('svg.weight-chart')).not.toBeNull();
    expect(weightSection.querySelectorAll('circle.chart-dot').length).toBe(3);

    const plansSection = compiled.querySelector('[data-testid="section-workout-plans"]') as HTMLElement;
    expect(plansSection).not.toBeNull();
    expect(plansSection.textContent).toContain('Upper Body Strength');
    expect(plansSection.textContent).toContain('HIIT Cardio Burn');
    expect(plansSection.textContent).toContain('Completed');
    expect(plansSection.textContent).toContain('Planned');

    const historySection = compiled.querySelector('[data-testid="section-exercise-history"]') as HTMLElement;
    expect(historySection).not.toBeNull();
    expect(historySection.textContent).toContain('5K Tempo Run');
    expect(historySection.textContent).toContain('340 kcal');
  });

  it('should call authService.logout() when Logout button is clicked', () => {
    getDashboardSpy.mockReturnValue(of(sampleDashboard));

    const fixture = TestBed.createComponent(FitnessDashboardComponent);
    fixture.detectChanges();

    const logoutButton = fixture.nativeElement.querySelector(
      '[data-testid="logout-button"]'
    ) as HTMLButtonElement;
    expect(logoutButton).not.toBeNull();

    logoutButton.click();

    expect(logoutSpy).toHaveBeenCalledTimes(1);
  });

  it('should display error message when dashboard fetch fails', () => {
    getDashboardSpy.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 500,
            error: { message: 'Server unavailable' }
          })
      )
    );

    const fixture = TestBed.createComponent(FitnessDashboardComponent);
    fixture.detectChanges();

    const errorPanel = fixture.nativeElement.querySelector(
      '[data-testid="dashboard-error"]'
    ) as HTMLElement;
    expect(errorPanel).not.toBeNull();
    expect(errorPanel.textContent).toContain('Server unavailable');
  });
});
