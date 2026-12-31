import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Subject, of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { AuthResponse } from '../../../core/models/auth.models';
import { AuthService } from '../../../core/services/auth.service';
import { RegisterComponent } from './register.component';

describe('RegisterComponent', () => {
  let registerSpy: ReturnType<typeof vi.fn>;
  let routerNavigateSpy: ReturnType<typeof vi.spyOn>;

  beforeEach(async () => {
    registerSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [RegisterComponent],
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: { register: registerSpy }
        }
      ]
    }).compileComponents();

    const router = TestBed.inject(Router);
    routerNavigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  it('should block submission and show field error when password is shorter than 8 characters', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      fullName: 'Jane Doe',
      email: 'jane@example.com',
      password: 'short',
      confirmPassword: 'short'
    });

    component.onSubmit();
    fixture.detectChanges();

    expect(registerSpy).not.toHaveBeenCalled();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Password must be at least 8 characters.');
  });

  it('should block submission and show field error when passwords do not match', () => {
    const fixture = TestBed.createComponent(RegisterComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      fullName: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123!',
      confirmPassword: 'DifferentPassword123!'
    });

    component.onSubmit();
    fixture.detectChanges();

    expect(registerSpy).not.toHaveBeenCalled();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Passwords do not match.');
  });

  it('should disable submit button while isLoading is true', () => {
    const pending$ = new Subject<AuthResponse>();
    registerSpy.mockReturnValue(pending$.asObservable());

    const fixture = TestBed.createComponent(RegisterComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      fullName: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123!',
      confirmPassword: 'Password123!'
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

  it('should display 409 duplicate email error message', () => {
    registerSpy.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 409,
            error: { message: 'An account with this email already exists.' }
          })
      )
    );

    const fixture = TestBed.createComponent(RegisterComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      fullName: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123!',
      confirmPassword: 'Password123!'
    });

    component.onSubmit();
    fixture.detectChanges();

    const alert = fixture.nativeElement.querySelector('.alert-error') as HTMLElement;
    expect(alert).not.toBeNull();
    expect(alert.textContent).toContain('An account with this email already exists.');
  });

  it('should navigate to /dashboard on successful registration', () => {
    registerSpy.mockReturnValue(
      of({
        token: 'jwt-token',
        user: { id: '1', fullName: 'Jane Doe', email: 'jane@example.com' }
      })
    );

    const fixture = TestBed.createComponent(RegisterComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      fullName: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123!',
      confirmPassword: 'Password123!'
    });

    component.onSubmit();

    expect(registerSpy).toHaveBeenCalledWith({
      fullName: 'Jane Doe',
      email: 'jane@example.com',
      password: 'Password123!',
      confirmPassword: 'Password123!'
    });
    expect(routerNavigateSpy).toHaveBeenCalledWith(['/dashboard']);
  });
});
