# Retask.WebApi

A smart task management API that helps you decide what to work on today.

Given a set of tasks and the number of hours available, Retask sorts them by priority and estimated duration, then suggests which tasks you should tackle today. Once a task is completed, it is marked as done and won't resurface until its waiting period has elapsed.

## Features

- Task list with priority, estimated duration and recurrence
- Daily planning based on available minutes
- Projects and tasks with per-user ownership (admins can access everything)
- JWT authentication with refresh token rotation, logout and BCrypt password hashing
- Blazor Web App frontend (BFF + cookie) with Today plan, Projects, Tasks, History and Account pages
- Validation, `OperationResult` and `ProblemDetails` error responses
- Health checks, CORS, rate limiting on auth endpoints, JSON logging and optional OpenTelemetry (OTLP)

## Stack and architecture

- .NET 10 / C# 14, ASP.NET Core MVC controllers, EF Core + Npgsql (PostgreSQL), Scalar/OpenAPI
- xUnit + FluentAssertions 7

| Layer | Project | Responsibility |
|---|---|---|
| Presentation | `1. Retask.WebApi` | Controllers, filters, auth/JWT wiring, health, CORS, rate limiting, telemetry |
| Application | `2. Retask.Application` | Use cases, DTOs, validation, ports (`Interfaces`) |
| Domain | `3. Retask.Domain` | Entities, rules, repository contracts |
| Infrastructure | `4. Retask.Infrastructure` | EF Core persistence, repositories, JWT token service, health check |
| Cross-cutting | `5. Retask.XCutting` | `OperationResult`, `Error`/`Errors` |
| Web frontend | `7. Retask.Web` | Blazor Web App (interactive server) acting as BFF with an HttpOnly cookie session; talks to the API over HTTP |
| Tests | `tests/` | One test project per layer plus `Retask.Architecture.Tests` and `Retask.Web.Tests` |

Dependencies: `Presentation → Application + Infrastructure`, `Infrastructure → Application + Domain`, `Application → Domain + XCutting`, `XCutting` isolated.

## Requirements

- .NET SDK `10.0.404` (pinned in `global.json`, roll forward within .NET 10)
- PostgreSQL database (e.g. Neon)
- `dotnet-ef` tool only for migrations: `dotnet tool install --global dotnet-ef --version 10.*`

## Local configuration

Secrets are never stored in `appsettings*.json`. Use user-secrets for the current user in Development:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=retask;Username=retask;Password=YOUR_PASSWORD" --project "1. Retask.WebApi/Retask.WebApi.csproj"
dotnet user-secrets set "Jwt:Key" "YOUR_RANDOM_KEY_AT_LEAST_32_CHARS" --project "1. Retask.WebApi/Retask.WebApi.csproj"
```

`1. Retask.WebApi/appsettings.Development.json` is gitignored and only contains logging configuration.

Non-secret settings live in `1. Retask.WebApi/appsettings.json`:

| Section | Keys | Notes |
|---|---|---|
| `ConnectionStrings` | `DefaultConnection` | Placeholder only; override with user-secrets, environment variable `ConnectionStrings__DefaultConnection` or a vault |
| `Jwt` | `Key`, `Issuer`, `Audience`, `AccessTokenMinutes`, `RefreshTokenExpiresDays` | `Key` must be at least 32 characters; values are validated at startup (default access token 15 minutes, refresh token 30 days) |
| `Cors` | `AllowedOrigins` | Array of allowed origins; empty disallows cross-origin browser calls |
| `RateLimiting` | `AuthPermitLimit`, `AuthWindowSeconds` | Per-IP fixed window for `/api/auth/*` (default 10 requests per 60s) |
| `OpenTelemetry` | `ServiceName`, `OtlpEndpoint` | Traces and metrics are always collected; OTLP export is enabled only when `OtlpEndpoint` is set |
| `Logging` | `LogLevel`, `Console:FormatterName` | Console logs are JSON (`json`) |

## Run

```bash
dotnet restore Retask.slnx
dotnet run --project "1. Retask.WebApi/Retask.WebApi.csproj" --launch-profile http
```

- Scalar UI: `http://localhost:5294/scalar/v1`
- OpenAPI document: `http://localhost:5294/openapi/v1.json`
- Liveness (no dependencies): `GET /health/live`
- Readiness (includes PostgreSQL check): `GET /health`

For the Blazor frontend, start the API first and then run the web app in another terminal:

```bash
dotnet run --project "7. Retask.Web/Retask.Web.csproj" --launch-profile http
```

- Web UI: `http://localhost:5019` (redirects to `/login` until you sign in)
- `7. Retask.Web` is a BFF: the browser only receives an HttpOnly session cookie; access/refresh tokens stay on the server (`BffTokenStore`) and the server calls the API configured in `WebApi:BaseUrl` (default `http://localhost:5294`).

## Docker

```bash
docker build --file "1. Retask.WebApi/Dockerfile" --tag retask-webapi .
docker run --rm -p 8080:8080 -e "ConnectionStrings__DefaultConnection=YOUR_CONNECTION_STRING" -e "Jwt__Key=YOUR_RANDOM_KEY_AT_LEAST_32_CHARS" retask-webapi
```

The image is built and verified in CI by the `docker-build` job.

## API and errors

- Auth: `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout`, `GET /api/auth/me` (Bearer required), `PUT /api/auth/password` (Bearer required; revokes all refresh tokens)
- Projects: `GET/POST /api/projects`, `GET/PUT/DELETE /api/projects/{id}`
- Tasks: `GET/POST /api/tasks`, `GET/PUT/DELETE /api/tasks/{id}`, `GET /api/tasks/project/{projectId}`, `GET /api/tasks/{id}/completions`
- `GET /api/projects` and `GET /api/tasks` are paginated: `page` (default 1) and `pageSize` (default 20, max 100); response is `{ items, page, pageSize, totalCount, totalPages }`
- Plan: `POST /api/plan`, `POST /api/plan/complete`, `GET /api/plan/history?date=yyyy-MM-dd`

All endpoints except auth and health require a Bearer JWT. Request DTOs are validated with DataAnnotations (automatic `400`). Expected errors are returned as `application/problem+json` with `status`, `title`, `detail`, `instance` and a `code` extension (e.g. `project.not_found`, `common.forbidden`, `auth.invalid_credentials`).

## Database migrations

Migrations live in `4. Retask.Infrastructure/Migrations`. Create a new migration:

```bash
dotnet ef migrations add MigrationName \
  --project "4. Retask.Infrastructure/Retask.Infrastructure.csproj" \
  --startup-project "1. Retask.WebApi/Retask.WebApi.csproj"
```

Apply migrations (uses the connection string from configuration/user-secrets):

```bash
bash scripts/apply-migrations.sh
```

On Windows PowerShell, use Git Bash explicitly (the `bash` command on PATH may be the WSL stub) or run `dotnet ef` directly:

```powershell
& "$env:ProgramFiles\Git\bin\bash.exe" scripts/apply-migrations.sh

dotnet ef database update --project "4. Retask.Infrastructure/Retask.Infrastructure.csproj" --startup-project "1. Retask.WebApi/Retask.WebApi.csproj"
```

## Tests and quality

```bash
dotnet build Retask.slnx --configuration Release
dotnet test Retask.slnx
dotnet format Retask.slnx --verify-no-changes
bash scripts/check-sensitive.sh
bash scripts/check-backdoors.sh
```

CI runs `.github/workflows/ci.yml` (`build-test` and `docker-build`) and `.github/workflows/pr-security.yml` (`pr-security`) on every pull request; all are required checks on `main`.

## Azure deployment

`.github/workflows/cd.yml` builds and pushes `ghcr.io/nuriia99/retask-api` and `ghcr.io/nuriia99/retask-web`, then deploys both to Azure Container Apps using GitHub OIDC (no stored Azure secret).

Required GitHub configuration:

- Secrets: `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `NEON_CONNECTION_STRING`, `JWT_KEY`.
- Variables: `AZURE_RESOURCE_GROUP`, `AZURE_CONTAINER_APPS_ENV`, `AZURE_CONTAINER_APP`, `AZURE_WEB_APP`.

The BFF calls the API through `WebApi__BaseUrl`; both run with `min 0 / max 1` replicas, and the API reads its connection string and JWT key from Container Apps secrets.
