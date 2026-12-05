# NewsPortal Backend

ASP.NET Core 9 Web API for the NewsPortal news platform (layered architecture: Domain, Application, Infrastructure, API).

## Features

- Registration, login, JWT access tokens (30 min) and **rotating refresh tokens** (7 days)
- Email verification and password reset (tokens are stored **hashed**, SHA-256)
- News workflow: `Draft` -> `PendingReview` -> `Published` / `Rejected`
- Categories, cities, tags, multi-image news, slugs, featured / popular / related news
- Comments with moderation, reactions, bookmarks, notifications
- Newsletter with double opt-in and unsubscribe tokens
- Rate limiting, security headers, CORS, Serilog file logging, global exception handling

## News statuses

| Status | Meaning | Visible to |
| --- | --- | --- |
| `Draft` | Saved, not submitted | author, admin |
| `PendingReview` | Waiting for an admin | author, admin |
| `Published` | Public | everyone |
| `Rejected` | Declined by an admin | author, admin |

Comments, reactions, bookmarks and view counting only work on **published** news; unpublished news returns `404` to everyone else.

## Getting started

```bash
dotnet restore
dotnet tool restore                      # installs dotnet-ef 9.0.x
dotnet ef database update --project NewsPortal.Infrastructure --startup-project NewsPortal.API
dotnet run --project NewsPortal.API
dotnet test
```

### Configuration

Never commit secrets. Use `dotnet user-secrets` (development) or environment variables (production; `__` replaces `:`).

| Key | Required | Description |
| --- | --- | --- |
| `ConnectionStrings:sqlconnection` | yes | SQL Server connection string |
| `Jwt:Key` | yes | Signing key, at least 32 characters |
| `Jwt:Issuer`, `Jwt:Audience` | yes | JWT issuer / audience |
| `Jwt:AccessTokenExpiryInMinutes` | no | Default 30 |
| `Jwt:RefreshTokenExpiryInDays` | no | Default 7 |
| `Cors:AllowedOrigins` | yes | Array of frontend origins |
| `Frontend:BaseUrl` | yes | Used in email links (`/verify-email`, `/reset-password`, `/newsletter/...`) |
| `Email:SmtpHost`, `Email:SmtpPort`, `Email:Username`, `Email:Password`, `Email:FromEmail`, `Email:FromName` | yes | SMTP (MailKit). Port 465 = implicit TLS, otherwise STARTTLS. Without SMTP, emails fail (registration still succeeds; users can "resend verification") |
| `Seed:Admin:Username`, `Seed:Admin:Email`, `Seed:Admin:Password`, `Seed:Admin:FullName` | first run | Creates the **first admin** only when no admin exists (email pre-verified) |
| `ForwardedHeaders:KnownProxies` | behind a proxy | IPs of your reverse proxy so rate limiting sees the real client IP |
| `ForwardedHeaders:TrustAllProxies` | optional | `true` only if the API is not reachable directly from the internet |

Example (development):

```bash
cd NewsPortal.API
dotnet user-secrets set "Jwt:Key" "<at-least-32-random-characters>"
dotnet user-secrets set "Email:Password" "<smtp-app-password>"
dotnet user-secrets set "Seed:Admin:Username" "admin"
dotnet user-secrets set "Seed:Admin:Email" "admin@example.com"
dotnet user-secrets set "Seed:Admin:Password" "<strong-password>"
```

## Security notes

- Email must be verified to submit news or comments (policy `VerifiedEmail`, checked against the database). Changing the email resets verification and invalidates old verification links.
- Refresh, reset and verification tokens are hashed in the database; changing/resetting a password or changing a role revokes all refresh tokens; a new forgot-password request invalidates older links.
- Every authenticated request re-checks that the account is active and that the role matches the token.
- An admin cannot change their own role (so the last admin can never be demoted).
- Login runs a BCrypt verification even for unknown users and only reveals an inactive account after a correct password.
- Uploads: jpg/png/webp, 2 MB per file, max 10 images per news, request size limited, magic-byte check, images are **re-encoded** (EXIF/GPS/XMP removed, EXIF rotation applied, max 4096 px), files are deleted if the database write fails.
- Individual news images can be deleted without deleting the other images belonging to the same news item. The image must belong to the specified news item, and the operation is restricted to an authorized admin or the news author.
- Newsletter: double opt-in, hashed tokens, a 5-minute per-email throttle, identical responses for known/unknown emails.

### Rate limits (per client IP)

| Policy | Limit |
| --- | --- |
| Login | 5 / minute |
| Register | 5 / 15 min |
| Forgot password, Resend verification | 3 / 15 min |
| Refresh, Logout | 20 / minute |
| Newsletter subscribe | 3 / 15 min |
| Newsletter confirm | 5 / minute |
| Newsletter unsubscribe | 5 / 15 min |
| View counter (`POST /news/{id}/view`) | 1 / 30 min per IP and news |

Exceeded limits return `429`.

## API

All responses use `ApiResponse<T>`: `{ isSuccess, data, message, errors, errorCode }`. Messages are in Persian.

| Area | Endpoints |
| --- | --- |
| Auth | `POST /api/auth/register`, `login`, `refresh`, `logout`, `verify-email`, `resend-verification`, `forgot-password`, `reset-password` |
| News | `GET /api/news` (`pageNumber`, `pageSize`, `categoryId`, `cityId`, `search` max 100 chars, `status` admin only), `GET /api/news/mine`, `GET /api/news/{id}`, `GET /api/news/by-slug/{slug}`, `GET /api/news/popular|featured`, `GET /api/news/{id}/related`, `POST /api/news/{id}/view`, `POST/PUT /api/news` (verified email), `DELETE /api/news/{id}`, `DELETE /api/news/{id}/images/{imageId}` (admin or news author), `PUT /api/news/{id}/status` (admin), `PUT /api/news/{id}/featured` (admin) |
| Lookups | `/api/categories`, `/api/cities`, `/api/tags` (write = admin) |
| Comments | `GET/POST /api/news/{id}/comments`, `GET /api/comments/pending`, `PUT /api/comments/{id}/approve|reject`, `DELETE /api/comments/{id}` |
| Reactions / bookmarks | `GET/PUT /api/news/{id}/reaction`, `GET /api/bookmarks`, `GET/POST/DELETE /api/news/{id}/bookmark` |
| Profile / users | `GET/PUT /api/profile`, `PUT /api/profile/change-password`, `GET /api/users`, `PUT /api/users/{id}/role` (admin) |
| Notifications | `GET /api/notifications`, `unread-count`, `PUT {id}/read`, `read-all` |
| Newsletter | `POST /api/newsletter/subscribe`, `confirm`, `unsubscribe` |

List endpoints return a **summary** (first 300 characters of `content`); the detail endpoints return the full text.

## Tests

`dotnet test` runs the unit tests (xUnit + Moq): news service, bookmark/comment/reaction status rules, newsletter, token hashing. Integration tests for authentication and password reset are still missing.

## Known limitations

- Newsletter dispatch (sending issues) is not implemented. Unsubscribe tokens are stored hashed and emailed once at confirmation; when sending issues is added, generate per-issue signed links (for example an HMAC of the address) instead of relying on the stored hash.
- Search uses `LIKE` on `nvarchar(max)`; for large databases add a SQL Server full-text index.
- `FluentValidation.AspNetCore` (automatic validation) is deprecated upstream but still works; plan a migration to manual validation filters.