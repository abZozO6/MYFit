import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, finalize, of, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AuthResponse,
  ForgotPasswordRequest,
  LoginRequest,
  MessageResponse,
  RegisterRequest,
  ResetPasswordRequest,
  UserResponse
} from '../models/auth.models';

const TOKEN_STORAGE_KEY = 'fittrack_token';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly authBaseUrl = `${environment.apiUrl}/auth`;

  private readonly _currentUser = signal<UserResponse | null>(null);
  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this._currentUser() !== null);

  getToken(): string | null {
    if (typeof localStorage === 'undefined') {
      return null;
    }
    return localStorage.getItem(TOKEN_STORAGE_KEY);
  }

  clearAuthState(): void {
    if (typeof localStorage !== 'undefined') {
      localStorage.removeItem(TOKEN_STORAGE_KEY);
    }
    this._currentUser.set(null);
  }

  register(payload: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authBaseUrl}/register`, payload)
      .pipe(tap((response) => this.setSession(response)));
  }

  login(payload: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.authBaseUrl}/login`, payload)
      .pipe(tap((response) => this.setSession(response)));
  }

  loadCurrentUser(): Observable<UserResponse | null> {
    const token = this.getToken();
    if (!token) {
      this._currentUser.set(null);
      return of(null);
    }

    return this.http.get<UserResponse>(`${this.authBaseUrl}/me`).pipe(
      tap((user) => this._currentUser.set(user)),
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.clearAuthState();
        } else {
          this._currentUser.set(null);
        }
        return of(null);
      })
    );
  }

  logout(): Observable<MessageResponse> {
    return this.http
      .post<MessageResponse>(`${this.authBaseUrl}/logout`, {})
      .pipe(
        catchError(() => of({ message: 'Logged out successfully.' })),
        finalize(() => {
          this.clearAuthState();
          void this.router.navigate(['/login']);
        })
      );
  }

  forgotPassword(email: string): Observable<MessageResponse> {
    const payload: ForgotPasswordRequest = { email };
    return this.http.post<MessageResponse>(`${this.authBaseUrl}/forgot-password`, payload);
  }

  resetPassword(payload: ResetPasswordRequest): Observable<MessageResponse> {
    return this.http.post<MessageResponse>(`${this.authBaseUrl}/reset-password`, payload);
  }

  private setSession(response: AuthResponse): void {
    if (typeof localStorage !== 'undefined') {
      localStorage.setItem(TOKEN_STORAGE_KEY, response.token);
    }
    this._currentUser.set(response.user);
  }
}
