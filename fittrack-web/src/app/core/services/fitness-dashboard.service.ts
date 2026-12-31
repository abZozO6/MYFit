import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { FitnessDashboardResponse } from '../models/auth.models';

@Injectable({
  providedIn: 'root'
})
export class FitnessDashboardService {
  private readonly http = inject(HttpClient);
  private readonly dashboardUrl = `${environment.apiUrl}/fitness/dashboard`;

  getDashboard(): Observable<FitnessDashboardResponse> {
    return this.http.get<FitnessDashboardResponse>(this.dashboardUrl);
  }
}
