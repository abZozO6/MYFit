import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Subject, of } from 'rxjs';
import { vi } from 'vitest';
import { MessageResponse } from '../../../core/models/auth.models';
import { AuthService } from '../../../core/services/auth.service';
import { ForgotPasswordComponent } from './forgot-password.component';

describe('ForgotPasswordComponent', () => {
  let forgotPasswordSpy: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    forgotPasswordSpy = vi.fn();

    await TestBed.configureTestingModule({
      imports: [ForgotPasswordComponent],
      providers: [
        provideRouter([]),
        {
          provide: AuthService,
          useValue: { forgotPassword: forgotPasswordSpy }
        }
      ]
    }).compileComponents();
  });

  it('should render Email label and Back to Log in link', () => {
    const fixture = TestBed.createComponent(ForgotPasswordComponent);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('label[for="forgot-email"]')?.textContent).toContain('Email');

    const backLink = compiled.querySelector('a[href="/login"]');
    expect(backLink?.textContent).toContain('Back to Log in');
  });

  it('should block submission and show validation error for invalid email', () => {
    const fixture = TestBed.createComponent(ForgotPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({ email: 'invalid-email' });
    component.onSubmit();
    fixture.detectChanges();

    expect(forgotPasswordSpy).not.toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Enter a valid email address.');
  });

  it('should disable submit button while isLoading is true', () => {
    const pending$ = new Subject<MessageResponse>();
    forgotPasswordSpy.mockReturnValue(pending$.asObservable());

    const fixture = TestBed.createComponent(ForgotPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({ email: 'jane@example.com' });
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

  it('should display the generic success message returned by the backend after submission', () => {
    const genericMessage =
      'If an account with that email exists, a password reset link has been sent.';
    forgotPasswordSpy.mockReturnValue(of({ message: genericMessage }));

    const fixture = TestBed.createComponent(ForgotPasswordComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.form.setValue({ email: 'jane@example.com' });
    component.onSubmit();
    fixture.detectChanges();

    expect(forgotPasswordSpy).toHaveBeenCalledWith('jane@example.com');
    const alert = fixture.nativeElement.querySelector('.alert-success') as HTMLElement;
    expect(alert).not.toBeNull();
    expect(alert.textContent).toContain(genericMessage);
  });
});
