# Upstream starter verification, 1 January 2027

This is evidence for the original starter implementation, not the generated consumer's application.

| Check | Observed result |
|---|---|
| .NET SDK 10.0.405 build | 0 warnings, 0 errors |
| PostgreSQL 17.12 initial migration | Applied on isolated empty database |
| Repeat migration | No pending migration; already up to date |
| EF model comparison | No pending model changes |
| NuGet transitive vulnerability audit | No known vulnerable packages reported by configured source |
| HTTP sample smoke | 15 of 15 checks passed, including concurrent updates |
| Scalar | HTTP 200 |
| dotnet new install / generate ExampleService | Installed and generated successfully |
| Generated solution build | 0 warnings, 0 errors |
| Generated database migration and smoke | Fresh database migrated; 15 of 15 checks passed |
| Production startup without demo opt-in | Task API and OpenAPI returned 404 |
| Generated agent documentation | AGENTS.md, CLAUDE.md and central rules present |

A smoke test caught a timestamp precision difference between the create response and the PostgreSQL record. The implementation now normalizes creation time to milliseconds; the exact persisted-record assertion passes.

## Limitations
The local PostgreSQL binary was run directly; the Docker Compose path and hosted GitHub Actions workflow have not been executed. The starter intentionally does not implement real authentication, tenant/role access, or business-specific workflows. No production environment was deployed.
