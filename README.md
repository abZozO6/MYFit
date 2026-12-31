# FitTrack — Fitness Dashboard

Full-stack authentication, password recovery, and protected fitness dashboard application built with an **ASP.NET Core Web API (.NET 8)** backend following Layered Architecture and an **Angular** standalone frontend.

---

## Architecture & Project Structure

### Backend (`Project.sln`)
- **`Project.Domain`** — Core domain entities (`User`, `PasswordResetToken`).
- **`Project.Application`** — DataAnnotations DTOs, custom HTTP-mapped exceptions (`BadRequestException`, `ConflictException`, `UnauthorizedException`), service/repository interfaces, `AuthService`, and `FitnessDashboardService`.
- **`Project.Infrastructure`** — EF Core `AppDbContext` with `Npgsql.EntityFrameworkCore.PostgreSQL`, Fluent API entity configurations (`UserConfiguration`, `PasswordResetTokenConfiguration`), repositories, `BcryptPasswordHasher`, `JwtTokenService`, `MailKitEmailService`, and DI registration.
- **`Project.API`** — `AuthController`, `FitnessDashboardController`, `GlobalExceptionMiddleware`, JWT Bearer authentication, CORS policy for `http://localhost:4200`, and Swagger/OpenAPI with Bearer authorization.
- **`Project.Tests`** — xUnit unit tests (EF Core InMemory, BCrypt, JWT, `AuthService`, DTO validation) and end-to-end integration tests via `Microsoft.AspNetCore.Mvc.Testing`.

### Frontend (`fittrack-web/`)
- **`src/styles.scss`** — Dark-mode FitTrack design system (`#0F172A` Dark Navy background, `#1E293B` Slate surfaces, `#06B6D4` Cyan accents, `#EF4444` / `#10B981` status colors) responsive from `375px` mobile to `1440px` desktop.
- **`src/app/core/`** — TypeScript models, signal-based `AuthService` (with startup session restoration via `provideAppInitializer`), `FitnessDashboardService`, functional `authInterceptor`, and functional `authGuard` / `guestGuard`.
- **`src/app/features/auth/`** — Reactive-form standalone pages for **Login**, **Register**, **Forgot Password**, and **Reset Password**.
- **`src/app/features/dashboard/`** — Protected **My Fitness Dashboard** displaying Daily Activity KPIs, Weight Tracking with an SVG progress chart, Workout Plans, and Exercise History.
- **`src/app/shared/components/brand-logo/`** — Reusable `<app-brand-logo>` component with the FitTrack wordmark and pulse SVG icon.

---

## Security & Authentication Highlights

- **Password Hashing:** Salted BCrypt hashing via `BCrypt.Net-Next`.
- **JWT Authentication:** HMAC-SHA256 signed JWTs carrying `NameIdentifier`, `Email`, and `Name` claims, validated on protected endpoints (`/api/auth/me`, `/api/fitness/dashboard`).
- **Anti-Enumeration:**
  - `POST /api/auth/login` returns `401 Unauthorized` with `"Invalid email or password"` for both unknown emails and wrong passwords.
  - `POST /api/auth/forgot-password` always returns `200 OK` with `"If an account with that email exists, a password reset link has been sent."`
- **Password Reset Security:** Cryptographically random 32-byte URL-safe tokens stored as SHA-256 hashes, single-use (`UsedAt`), and strictly valid for 15 minutes (`ExpiresAt`).
- **Global Error Handling:** `GlobalExceptionMiddleware` maps `400`, `401`, `409`, and `500` responses cleanly without leaking stack traces in production.

---

## Tech Stack

| Layer | Technologies |
| --- | --- |
| **Backend** | .NET 8, ASP.NET Core Web API, Entity Framework Core 8, Npgsql PostgreSQL, BCrypt.Net-Next, JWT Bearer, MailKit, Swashbuckle (Swagger) |
| **Frontend** | Angular (Standalone Components, Signals, Reactive Forms, Functional Guards & Interceptors), SCSS |
| **Testing** | xUnit, Moq, EF Core InMemory, `Microsoft.AspNetCore.Mvc.Testing`, Vitest + jsdom |

---

## Getting Started

### Prerequisites
- [.NET 8 SDK / Runtime](https://dotnet.microsoft.com/) and `dotnet-ef` CLI tool
- [PostgreSQL](https://www.postgresql.org/) running locally (default port `5432`)
- [Node.js & npm](https://nodejs.org/)

### 1. Backend Setup (`Project.API`)

Configure local secrets using .NET User Secrets (never commit real credentials to `appsettings.json`):

```powershell
dotnet user-secrets init --project Project.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=auth_api_db;Username=postgres;Password=YOUR_POSTGRES_PASSWORD" --project Project.API
dotnet user-secrets set "Jwt:Key" "replace-with-a-secure-secret-key-at-least-32-chars" --project Project.API
```

*(Optional SMTP settings for password reset emails can be set with `Smtp:Host`, `Smtp:Port`, `Smtp:Username`, `Smtp:Password`, `Smtp:FromEmail`, and `FrontendUrl`.)*

Create/apply the EF Core database migration:

```powershell
dotnet ef migrations add InitialCreate --project Project.Infrastructure --startup-project Project.API
dotnet ef database update --project Project.Infrastructure --startup-project Project.API
```

Run the API on `http://localhost:5000` (matching `fittrack-web/src/environments/environment.ts`):

```powershell
dotnet run --project Project.API --urls http://localhost:5000
```

Swagger UI is available in Development at `http://localhost:5000/swagger`.

### 2. Frontend Setup (`fittrack-web`)

```powershell
cd fittrack-web
npm install
npm start
```

Open `http://localhost:4200` in your browser.

---

## API Endpoints

| Method | Endpoint | Auth | Description |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Public | Register a new user (`201 Created` / `409 Conflict`) |
| `POST` | `/api/auth/login` | Public | Authenticate user and return JWT (`200 OK` / `401 Unauthorized`) |
| `GET` | `/api/auth/me` | Bearer JWT | Return current user profile (`Id`, `FullName`, `Email`) |
| `POST` | `/api/auth/logout` | Public | Logout confirmation (`200 OK`) |
| `POST` | `/api/auth/forgot-password` | Public | Request a 15-minute password reset link (`200 OK`) |
| `POST` | `/api/auth/reset-password` | Public | Reset password with one-time token (`200 OK` / `400 Bad Request`) |
| `GET` | `/api/fitness/dashboard` | Bearer JWT | Return authenticated user's fitness dashboard payload |

> **Note:** `/api/fitness/dashboard` loads the authenticated user's `FullName` from PostgreSQL and currently serves sample Daily Activity, Weight Tracking, Workout Plans, and Exercise History data.

---

## Running Tests

### Backend Tests (xUnit — 41 Unit & Integration Tests)
```powershell
dotnet test Project.sln
```

### Frontend Tests (Vitest — 40 Unit Tests across 11 Test Files)
```powershell
cd fittrack-web
npx ng test --watch=false
```
