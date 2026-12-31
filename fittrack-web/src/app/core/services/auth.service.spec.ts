import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { environment } from '../../../environments/environment';
import { AuthResponse, UserResponse } from '../models/auth.models';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let routerNavigateSpy: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    localStorage.clear();
    routerNavigateSpy = vi.fn().mockResolvedValue(true);

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: Router,
          useValue: { navigate: routerNavigateSpy }
        }
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should save token and update currentUser on login', () => {
    const authResponse: AuthResponse = {
      token: 'jwt-token-123',
      user: {
        id: 'user-1',
        fullName: 'Jane Doe',
        email: 'jane@example.com'
      }
    };

    let received: AuthResponse | undefined;
    service.login({ email: 'jane@example.com', password: 'Password123!' }).subscribe((res) => {
      received = res;
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(authResponse);

    expect(received).toEqual(authResponse);
    expect(service.getToken()).toBe('jwt-token-123');
    expect(service.currentUser()).toEqual(authResponse.user);
    expect(service.isAuthenticated()).toBe(true);
  });

  it('should load current user on refresh when token exists', () => {
    localStorage.setItem('fittrack_token', 'existing-jwt-token');
    const expectedUser: UserResponse = {
      id: 'user-1',
      fullName: 'Jane Doe',
      email: 'jane@example.com'
    };

    let loadedUser: UserResponse | null | undefined;
    service.loadCurrentUser().subscribe((user) => {
      loadedUser = user;
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/auth/me`);
    expect(req.request.method).toBe('GET');
    req.flush(expectedUser);

    expect(loadedUser).toEqual(expectedUser);
    expect(service.currentUser()).toEqual(expectedUser);
    expect(service.isAuthenticated()).toBe(true);
  });

  it('should clear token and set currentUser to null when loadCurrentUser receives 401', () => {
    localStorage.setItem('fittrack_token', 'expired-jwt-token');

    let loadedUser: UserResponse | null | undefined;
    service.loadCurrentUser().subscribe((user) => {
      loadedUser = user;
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/auth/me`);
    req.flush({ message: 'Unauthorized' }, { status: 401, statusText: 'Unauthorized' });

    expect(loadedUser).toBeNull();
    expect(service.getToken()).toBeNull();
    expect(service.currentUser()).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
  });

  it('should call logout endpoint, clear state, and navigate to /login', () => {
    localStorage.setItem('fittrack_token', 'active-jwt-token');
    service.login({ email: 'jane@example.com', password: 'Password123!' }).subscribe();
    httpMock.expectOne(`${environment.apiUrl}/auth/login`).flush({
      token: 'active-jwt-token',
      user: { id: 'user-1', fullName: 'Jane Doe', email: 'jane@example.com' }
    });

    service.logout().subscribe();

    const logoutReq = httpMock.expectOne(`${environment.apiUrl}/auth/logout`);
    expect(logoutReq.request.method).toBe('POST');
    logoutReq.flush({ message: 'Logged out successfully.' });

    expect(service.getToken()).toBeNull();
    expect(service.currentUser()).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
    expect(routerNavigateSpy).toHaveBeenCalledWith(['/login']);
  });
});
