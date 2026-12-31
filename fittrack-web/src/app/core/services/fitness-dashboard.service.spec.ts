import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { FitnessDashboardResponse } from '../models/auth.models';
import { FitnessDashboardService } from './fitness-dashboard.service';

describe('FitnessDashboardService', () => {
  let service: FitnessDashboardService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(FitnessDashboardService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch fitness dashboard data via GET /api/fitness/dashboard', () => {
    const mockResponse: FitnessDashboardResponse = {
      fullName: 'Jane Doe',
      dailyActivity: {
        steps: 8420,
        caloriesBurned: 540,
        activeMinutes: 52,
        dailyGoalPercent: 84
      },
      workoutPlans: [
        {
          id: 1,
          title: 'Upper Body Strength',
          focusArea: 'Chest & Back',
          durationMinutes: 45,
          completed: true
        }
      ],
      weightTracking: {
        currentWeightKg: 76.4,
        targetWeightKg: 74,
        history: [{ date: '2026-12-31', weightKg: 76.4 }]
      },
      exerciseHistory: [
        {
          date: '2026-12-31',
          exerciseName: 'Upper Body Strength',
          durationMinutes: 45,
          caloriesBurned: 320
        }
      ]
    };

    let result: FitnessDashboardResponse | undefined;
    service.getDashboard().subscribe((res) => {
      result = res;
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/fitness/dashboard`);
    expect(req.request.method).toBe('GET');
    req.flush(mockResponse);

    expect(result).toEqual(mockResponse);
  });
});
