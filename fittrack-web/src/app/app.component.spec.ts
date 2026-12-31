import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AppComponent } from './app.component';
import { routes } from './app.routes';
import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';
import { ForgotPasswordComponent } from './features/auth/forgot-password/forgot-password.component';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { ResetPasswordComponent } from './features/auth/reset-password/reset-password.component';
import { FitnessDashboardComponent } from './features/dashboard/fitness-dashboard.component';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideRouter(routes)]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render router-outlet', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('router-outlet')).not.toBeNull();
  });

  it('should register all expected application routes with guards', () => {
    expect(routes).toContainEqual({ path: '', redirectTo: 'dashboard', pathMatch: 'full' });
    expect(routes).toContainEqual({
      path: 'login',
      component: LoginComponent,
      canActivate: [guestGuard]
    });
    expect(routes).toContainEqual({
      path: 'register',
      component: RegisterComponent,
      canActivate: [guestGuard]
    });
    expect(routes).toContainEqual({ path: 'forgot-password', component: ForgotPasswordComponent });
    expect(routes).toContainEqual({ path: 'reset-password', component: ResetPasswordComponent });
    expect(routes).toContainEqual({
      path: 'dashboard',
      component: FitnessDashboardComponent,
      canActivate: [authGuard]
    });
    expect(routes).toContainEqual({ path: '**', redirectTo: 'login' });
  });
});
