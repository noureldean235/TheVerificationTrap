# The Verification Trap — Backend Safe Simulation

ASP.NET Core Web API (.NET 10), in-memory storage only. Includes BCrypt password hashing, JWT login, email change/verification, profiles, forum threads/reports, admin report review, progress tracking and a gated final vault.

## Important scope note
The supplied challenge brief describes a chain involving a verification race condition, unsafe HTML rendering and JavaScript execution inside an administrator's browser. This package intentionally does **not** implement an exploitable race condition, unsafe `innerHTML`, arbitrary JavaScript execution, a blind-XSS collector or a Playwright admin browser. Instead, the same application workflow is represented by server-validated training stages: (1) successful email verification, (2) authenticated profile-preview check, and (3) admin report-review simulation. A client cannot unlock the final flag by submitting an `executionContext=admin` claim. Frontends must render user-controlled values as text, never raw HTML.

This is a local coursework starter, not production authentication. All data disappears when the API restarts.

## Run
- Install .NET 10 SDK.
- Open `TheVerificationTrap.csproj` in Visual Studio and restore NuGet packages, then run; or use `dotnet restore` and `dotnet run`.
- Open `/openapi/v1.json` while running in Development.

## Seeded local admin
- Email: `admin@awarex.test`
- Password: `Admin-Local-Only-2026!`
- Change these and the JWT key in `appsettings.json` before sharing. Local-only credentials.

## API
Except register/login, routes require `Authorization: Bearer <JWT>`.

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| POST | `/api/email/change` | User |
| POST | `/api/email/verify` | User |
| GET | `/api/email/status` | User |
| GET | `/api/profile/{id}` | Owner/Admin |
| POST | `/api/profile/preview-check` | User |
| GET | `/api/forum/threads` | User |
| GET | `/api/forum/threads/{id}` | User |
| POST | `/api/forum/threads` | User |
| POST | `/api/forum/reports` | User |
| GET | `/api/admin/reports` | Admin |
| POST | `/api/admin/reports/{id}/review` | Admin |
| GET | `/api/lab/progress` | User |
| GET | `/api/lab/vault` | User |

## Sample request bodies
Register: `{"username":"student01","email":"student01@awarex.test","password":"Student-Password-123"}`

Login: `{"email":"student01@awarex.test","password":"Student-Password-123"}`

Change email: `{"newEmail":"student01-new@awarex.test"}` — local API returns a verification token for testing.

Verify: `{"token":"TOKEN_RETURNED_BY_CHANGE_EMAIL"}`

Create thread: `{"title":"My test thread","content":"A harmless test post."}`

Report: `{"threadId":1}`

## Frontend integration
CORS permits `http://localhost:5500` and `http://127.0.0.1:5500`. Send the JWT as a Bearer token. Treat profile and forum content as plain text (`textContent` or framework text interpolation).
