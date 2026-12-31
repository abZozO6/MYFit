import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';
import { authInterceptor } from './auth.interceptor';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let authServiceMock: { getToken: ReturnType<typeof vi.fn>; clearAuthState: ReturnType<typeof vi.fn> };
  let routerNavigateSpy: ReturnType<typeof vi.fn>;

  beforeEach(() => {
    authServiceMock = {
      getToken: vi.fn(),
      clearAuthState: vi.fn()
    };
    routerNavigateSpy = vi.fn().mockResolvedValue(true);

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: authServiceMock },
        { provide: Router, useValue: { navigate: routerNavigateSpy } }
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should attach Bearer token header when token exists', () => {
    authServiceMock.getToken.mockReturnValue('my-jwt-token');

    http.get(`${environment.apiUrl}/fitness/dashboard`).subscribe();

    const req = httpMock.expectOne(`${environment.apiUrl}/fitness/dashboard`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer my-jwt-token');
    req.flush({});
  });

  it('should clear auth state and redirect to /login on 401 from protected endpoints', () => {
    authServiceMock.getToken.mockReturnValue('stale-token');

    http.get(`${environment.apiUrl}/fitness/dashboard`).subscribe({
      error: () => {
        // expected 401 error
      }
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/fitness/dashboard`);
    req.flush({ message: 'Unauthorized' }, { status: 401, statusText: 'Unauthorized' });

    expect(authServiceMock.clearAuthState).toHaveBeenCalled();
    expect(routerNavigateSpy).toHaveBeenCalledWith(['/login']);
  });

  it('should NOT redirect on 401 from /auth/login', () => {
    authServiceMock.getToken.mockReturnValue(null);

    http.post(`${environment.apiUrl}/auth/login`, {}).subscribe({
      error: () => {
        // expected 401 error
      }
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/auth/login`);
    req.flush({ message: 'Invalid email or password' }, { status: 401, statusText: 'Unauthorized' });

    expect(authServiceMock.clearAuthState).not.toHaveBeenCalled();
    expect(routerNavigateSpy).not.toHaveBeenCalled();
  });
});
