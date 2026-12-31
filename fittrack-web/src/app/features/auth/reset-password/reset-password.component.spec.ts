import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, Router, convertToParamMap, provideRouter } from '@angular/router';
import { Subject, of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { MessageResponse } from '../../../core/models/auth.models';
import { AuthService } from '../../../core/services/auth.service';
import { ResetPasswordComponent } from './reset-password.component';

describe('ResetPasswordComponent', () => {
  let resetPasswordSpy: ReturnType<typeof vi.fn>;
  let routerNavigateSpy: ReturnType<typeof vi.spyOn>;

  function configureTestingModule(tokenParam: string | null) {
    resetPasswordSpy = vi.fn();

    TestBed.configureTestingModule({
      imports: [ResetPasswordComponent],
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: { resetPassword: resetPasswordSpy }
        },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              queryParamMap: convertToParamMap(tokenParam ? { token: tokenParam } : {})
            }
          }
        }
      ]
    });

    const router = TestBed.inject(Router);
    routerNavigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
  }

  it('should immediately show an error and forgot-password link when token is missing', async () => {
    configureTestingModule(null);
    await TestBed.compileComponents();

    const fixture = TestBed.createComponent(ResetPasswordComponent);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.alert-error')?.textContent).toContain(
      'missing a token'
    );
    expect(compiled.querySelector('a[href="/forgot-password"]')).not.toBeNull();
    expect(compiled.querySelector('form')).toBeNull();
  });

  it('should extract token from query params and validate password rules', async () => {
    configureTestingModule('reset-token-abc');
    await TestBed.compileComponents();

    const fixture = TestBed.createComponent(ResetPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    expect(component.token()).toBe('reset-token-abc');

    component.form.setValue({
      newPassword: 'short',
      confirmPassword: 'short'
    });
    component.onSubmit();
    fixture.detectChanges();

    expect(resetPasswordSpy).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain(
      'Password must be at least 8 characters.'
    );

    component.form.setValue({
      newPassword: 'NewPassword123!',
      confirmPassword: 'DifferentPassword123!'
    });
    component.onSubmit();
    fixture.detectChanges();

    expect(resetPasswordSpy).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Passwords do not match.');
  });

  it('should disable submit button while isLoading is true', async () => {
    configureTestingModule('reset-token-abc');
    await TestBed.compileComponents();

    const pending$ = new Subject<MessageResponse>();
    resetPasswordSpy.mockReturnValue(pending$.asObservable());

    const fixture = TestBed.createComponent(ResetPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      newPassword: 'NewPassword123!',
      confirmPassword: 'NewPassword123!'
    });
    component.onSubmit();
    fixture.detectChanges();

    const submitButton = fixture.nativeElement.querySelector(
      'button[type="submit"]'
    ) as HTMLButtonElement;
    expect(component.isLoading()).toBe(true);
    expect(submitButton.disabled).toBe(true);

    pending$.complete();
    fixture.detectChanges();
    expect(component.isLoading()).toBe(false);
    expect(submitButton.disabled).toBe(false);
  });

  it('should handle 400 expired or invalid token error and show link to /forgot-password', async () => {
    configureTestingModule('expired-token-xyz');
    await TestBed.compileComponents();

    resetPasswordSpy.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 400,
            error: { message: 'Reset link is invalid or has expired.' }
          })
      )
    );

    const fixture = TestBed.createComponent(ResetPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      newPassword: 'NewPassword123!',
      confirmPassword: 'NewPassword123!'
    });
    component.onSubmit();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.alert-error')?.textContent).toContain(
      'Reset link is invalid or has expired.'
    );
    expect(compiled.querySelector('a[href="/forgot-password"]')).not.toBeNull();
  });

  it('should redirect to /login with success message on 200 OK', async () => {
    configureTestingModule('valid-token-123');
    await TestBed.compileComponents();

    resetPasswordSpy.mockReturnValue(
      of({ message: 'Password has been reset successfully.' })
    );

    const fixture = TestBed.createComponent(ResetPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({
      newPassword: 'NewPassword123!',
      confirmPassword: 'NewPassword123!'
    });
    component.onSubmit();

    expect(resetPasswordSpy).toHaveBeenCalledWith({
      token: 'valid-token-123',
      newPassword: 'NewPassword123!',
      confirmPassword: 'NewPassword123!'
    });
    expect(routerNavigateSpy).toHaveBeenCalledWith(['/login'], {
      queryParams: { reset: 'true' },
      state: {
        successMessage: 'Password reset successful. Please log in with your new password.'
      }
    });
  });
});
