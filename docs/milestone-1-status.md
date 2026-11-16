# Milestone 1 status

Updated 16 November 2026. **Implementation prepared; acceptance gate not passed.**

## Completed source
- Dedicated PaikariFlow local Git repository and solution.
- ASP.NET Core API with liveness and dependency/schema readiness endpoints.
- EF Core PostgreSQL context, initial migration, schema marker and NuGet locks.
- React/TypeScript status page with loading, retry, error and degraded states.
- Local PostgreSQL Compose configuration, bound to loopback only.
- PowerShell development commands, README, scope assumptions and CI workflow.
- Three API contract cases: ready, degraded and process liveness.

## Verification evidence
- NuGet restore of API and tests: passed from cached packages after aligning EF Core.
- API and test-project compilation: passed. Tests compiling is not tests passing.
- PostgreSQL Compose configuration parsing: passed.
- Initial migration generated; it has NOT been applied to a live database.
- Runtime launch: blocked by Windows Application Control, error 0x800711C7 on Api.dll.
- HTTP smoke check: local socket access was forbidden in the execution environment.
- Test execution did not return a successful result and was stopped; not verified.
- npm registry ping: ENOTFOUND registry.npmjs.org; frontend install/build not verified.
- Docker Linux engine pipe unavailable; launching Docker Desktop did not make it available.
- GitHub CI is written but has not run remotely. No GitHub repository was created.
- ChatGPT project controls returned an error; no sidebar project was created.

## Exact remaining acceptance sequence
1. Open this folder in an approved .NET development environment with npm/NuGet access.
2. Start Docker Desktop and verify docker version reports a server.
3. Copy .env.example to .env and set a local password.
4. Run ./scripts/dev.ps1 restore; review and commit web/package-lock.json.
5. Run ./scripts/dev.ps1 db, then ./scripts/dev.ps1 migrate.
6. Run ./scripts/dev.ps1 api and ./scripts/dev.ps1 web in separate terminals.
7. Open http://127.0.0.1:5173; verify connected database and current schema.
8. Run ./scripts/dev.ps1 test and ./scripts/dev.ps1 smoke; record passing results.
9. Stop only this project's database service and confirm degraded state; restart it
   and confirm recovery. Do not remove its data volume.
10. Publish to the chosen Git remote when authorized and require a green CI run.

Only then mark milestone 1 complete and begin milestone 2 (identity and tenancy).
