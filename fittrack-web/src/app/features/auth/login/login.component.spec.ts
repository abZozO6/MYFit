import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Subject, of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { AuthResponse } from '../../../core/models/auth.models';
import { AuthService } from '../../../core/services/auth.service';
import { LoginComponent } from './login.component';

describe('LoginComponent', () => {
  let loginSpy: ReturnType<typeof vi.fn>;
  let routerNavigateSpy: ReturnType<typeof vi.spyOn>;

  beforeEach(async () => {
    loginSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: { login: loginSpy }
        }
      ]
    }).compileComponents();

    const router = TestBed.inject(Router);
    routerNavigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  it('should render navigation links for forgot password and register', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();

    const links = Array.from(
      fixture.nativeElement.querySelectorAll('a')
    ) as HTMLAnchorElement[];
    const hrefs = links.map((a) => a.getAttribute('href'));

    expect(hrefs).toContain('/forgot-password');
    expect(hrefs).toContain('/register');
  });

  it('should show "Invalid email or password" on 401 failed login', () => {
    loginSpy.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 401,
            error: { message: 'Invalid email or password' }
          })
      )
    );

    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      email: 'jane@example.com',
      password: 'WrongPassword!'
    });

    component.onSubmit();
    fixture.detectChanges();

    const alert = fixture.nativeElement.querySelector('.alert-error') as HTMLElement;
    expect(alert).not.toBeNull();
    expect(alert.textContent?.trim()).toBe('Invalid email or password');
  });

  it('should disable submit button while isLoading is true', () => {
    const pending$ = new Subject<AuthResponse>();
    loginSpy.mockReturnValue(pending$.asObservable());

    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      email: 'jane@example.com',
      password: 'Password123!'
    });

    component.onSubmit();
    fixture.detectChanges();

    const submitButton = fixture.nativeElement.querySelector(
      'button[type="submit"]'
    ) as HTMLButtonElement;
    expect(component.isLoading()).toBe(true);
    expect(submitButton.disabled).toBe(true);
    expect(fixture.nativeElement.querySelector('.btn-spinner')).not.toBeNull();

    pending$.complete();
    fixture.detectChanges();
    expect(component.isLoading()).toBe(false);
    expect(submitButton.disabled).toBe(false);
  });

  it('should navigate to /dashboard on successful login', () => {
    loginSpy.mockReturnValue(
      of({
        token: 'jwt-token',
        user: { id: '1', fullName: 'Jane Doe', email: 'jane@example.com' }
      })
    );

    const fixture = TestBed.createComponent(LoginComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      email: 'jane@example.com',
      password: 'Password123!'
    });

    component.onSubmit();

    expect(loginSpy).toHaveBeenCalledWith({
      email: 'jane@example.com',
      password: 'Password123!'
    });
    expect(routerNavigateSpy).toHaveBeenCalledWith(['/dashboard']);
  });
});
