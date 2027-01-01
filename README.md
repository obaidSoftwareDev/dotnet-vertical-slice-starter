# Vertical Slice API Starter

An installable .NET 10 Minimal API starter for building feature-first business applications. It shows how to organize a use case, validate requests, persist data, avoid lost updates, and test observable behaviour without adding a mediator or generic repository layer. Use it as a baseline, not an enterprise ERP or production-ready authentication system.

## What is inside
- ASP.NET Core Minimal APIs, FluentValidation, EF Core, PostgreSQL, Scalar/OpenAPI.
- Command and query slices for tasks: create, list, view, update and delete.
- Bounded pagination, request validation, optimistic concurrency, Problem Details, liveness/readiness.
- Explicit EF migration and a local PostgreSQL Compose service.
- AI-ready **AGENTS.md** and **CLAUDE.md**, sharing editable engineering rules, requirements, ADR, feature template, test plan, release checklist and timeline.

## Quick start
Install the .NET 10 SDK, Docker with Compose and Python 3 (only for the smoke test).

Clone the repository; from the clone, install the local template:
```bash
dotnet new install .
dotnet new slice-api -n MyService -o MyService
cd MyService
```
Alternatively work directly from the clone. Replace `MyService` with `SliceStarter` in the commands below when using the clone.

1. Copy `.env.example` to `.env`, set a unique local POSTGRES_PASSWORD and run:
```bash
docker compose up -d --wait
```
2. Set your connection string via environment variables. Bash example (replace the placeholder with your own password; use a simple random alphanumeric password for this development example):
```bash
export ConnectionStrings__Database='Host=localhost;Port=55432;Database=slicestarter;Username=slicestarter;Password=<your-local-password>'
dotnet tool restore
dotnet ef database update --project src/MyService.Api
dotnet run --project src/MyService.Api --launch-profile http
```
PowerShell: use `$env:ConnectionStrings__Database = '...'` instead. Do not commit .env or connection strings. The generated Compose database name and username remain consistent with the example, which the template engine may rename if casing matches the source name. Check compose.yaml when in doubt.

- API explorer: http://localhost:5180/scalar/v1
- OpenAPI: http://localhost:5180/openapi/v1.json
- Liveness: http://localhost:5180/health/live
- Readiness: http://localhost:5180/health/ready

## API
| Method | Path | Result |
|---|---|---|
| POST | /api/tasks | 201, item and version |
| GET | /api/tasks?page=1&size=25&completed=false | 200, paginated items |
| GET | /api/tasks/{id} | 200 or 404 |
| PUT | /api/tasks/{id} | 200, new version; stale version 409 |
| DELETE | /api/tasks/{id}?version={current-version} | 204 or 409/404 |

Example create JSON:
```json
{"title":"Review purchase request","description":"Synthetic example"}
```
Update with `title`, `description`, `completed`, and the current `version` returned by the API. Reload on conflict; never blindly retry a stale write.

## Testing
```bash
dotnet build
# With the API running against a dedicated disposable local test database:
python3 scripts/smoke.py http://localhost:5180
```
The smoke script creates and deletes synthetic tasks while testing invalid input, status codes, pagination and stale writes. Never point it at production.

## Make it yours
Start with [Project context](docs/PROJECT-CONTEXT.md) and [AI workflow](docs/AI-WORKFLOW.md). Read [Architecture](docs/ARCHITECTURE.md), then replace placeholders in [Rules](docs/PROJECT_RULES.md), [Requirements](docs/REQUIREMENTS.md), [Timeline](docs/TIMELINE.md) and [Security design](docs/SECURITY-DESIGN.md). Both AI entry points refer to the shared rules. Add a decision record when changing architecture. Use the feature specification and testing templates to track work without inventing evidence.

The sample does not provide authentication, multi-tenancy, role management, messaging or deployment by design. The demo routes and documentation are disabled outside Development unless explicitly enabled. Add appropriate security before using real business data. PostgreSQL is the supported provider; switching providers requires separate migrations and tests.

## Licence
MIT. Dependencies retain their own licences. Contributions and feedback are welcome.
