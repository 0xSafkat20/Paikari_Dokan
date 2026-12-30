# PaikariFlow

Inventory, sales and distribution for Bangladeshi wholesalers.

## Current scope
**Status: source prepared; milestone 1 acceptance is still pending.** See
`docs/milestone-1-status.md` for verified results and environment blockers.

Milestone 1 foundation: ASP.NET API, React status screen, PostgreSQL configuration,
initial EF migration, API contract tests and CI. Business operations and authentication
start in later milestones. This foundation must remain local/private.

## Requirements
.NET SDK 10.0.404 (or a newer 10.0.4xx patch), Node.js 24, Docker with its Linux
engine running, Git, internet access to NuGet/npm/container registries. Ports 5080,
5173 and 5432 must be available. The initial SDK/package pins use locally available
versions; review compatible security updates before production.

## Windows quick start
Run from this folder in PowerShell:

```powershell
Copy-Item .env.example .env
# Edit .env and replace its password; do not commit this file.
./scripts/dev.ps1 restore
./scripts/dev.ps1 db
./scripts/dev.ps1 migrate
./scripts/dev.ps1 api
```

In a second terminal:
```powershell
./scripts/dev.ps1 web
```

Open http://127.0.0.1:5173. The page displays real API and database state, including
an unavailable-database warning. It never shows fake successful connectivity.
The first successful npm install creates web/package-lock.json: review and commit it.
Subsequent installs use npm ci. NuGet package lockfiles should also be committed.

## Checks
```powershell
./scripts/dev.ps1 test
./scripts/dev.ps1 smoke
```
`test` runs API tests and the frontend typecheck/build. `smoke` needs the API and
PostgreSQL running and the migration applied. CI adds a real PostgreSQL migration
and readiness check. CI cannot run remotely until the repository is pushed.

For other operating systems: set ConnectionStrings__Database in your shell; run
`docker compose up -d --wait`, `dotnet tool restore`, `dotnet ef database update
--project src/Api`, and `dotnet run --project src/Api --no-launch-profile --urls
http://127.0.0.1:5080`. In web run `npm install` then `npm run dev`.

## API contract
* GET /health/live: 200 when the process runs; does not claim database availability.
* GET /api/v1/status: 200 with status=ready only after a real database connection,
  no pending EF migrations and a valid schema marker. Otherwise 503/degraded.
* GET /openapi/v1.json: available only with ASPNETCORE_ENVIRONMENT=Development.

Migrations run explicitly, never automatically on application startup. The React
development proxy forwards /api to localhost:5080 without permissive CORS.

## Structure
src/Api: application entry, persistence and dependency probe.
src/Modules: upcoming domain modules. src/Worker: future background jobs.
web: frontend. tests: API verification. infra: deployment notes.
docs: scope and progress. scripts: local workflow. compose.yaml: PostgreSQL.

## Troubleshooting
* Windows Application Control blocks Api.dll: use an approved developer environment
  or ask your device administrator to review the policy. Do not disable protections.
* Docker pipe/daemon error: start Docker Desktop with its Linux engine.
* Registry ENOTFOUND: restore packages from a network that can access npm/NuGet.
* 503 with migration-required: run the migrate task.
* API unavailable in the UI: start the API on port 5080.
* Access denied under .dotnet: use the supplied script, which sets a project-local CLI home.
* Database password change: an existing PostgreSQL volume retains its original
  password. Do not delete a volume containing data; update credentials deliberately.

## Package reproducibility
Backend package lockfiles are included. EF Core runtime/design/tooling use 10.0.4
to match the locally available dependency set; ASP.NET OpenAPI/testing use 10.0.14.
Before live use, review supported compatible security patches and regenerate locks.
Frontend direct dependencies are pinned, but its lockfile could not be generated
because npm registry resolution is blocked. Frontend installation, build and browser
verification remain pending. No external Git remote has been configured or pushed.

## Next milestone
Organizations, users, memberships, roles, branches, warehouses and tenant-isolation
tests. Do not add real customer records before authorization is implemented.


## Architecture at a Glance

```mermaid
flowchart LR
    Staff[Wholesaler staff] --> UI[React status screen<br/>Milestone 1]
    UI --> API[ASP.NET Core API<br/>.NET 10]
    API --> EF[Entity Framework Core<br/>initial migration]
    EF --> DB[(PostgreSQL)]
    API --> Tests[API contract tests + CI]
```

## Why This Project

Bangladeshi wholesalers (paikari) move large volumes to retailers on credit, with inventory, sales, and distribution tracked across notebooks and phone calls. PaikariFlow aims to give that workflow a proper system — starting, deliberately, with a tested foundation (API, database, migrations, contract tests, CI) before any business screens, so later inventory/sales/distribution milestones build on verified ground.

## Current Status

- ✅ Milestone 1 foundation source prepared: ASP.NET API, React status screen, PostgreSQL configuration, initial EF migration, API contract tests, CI
- 🚧 Still in progress: milestone 1 acceptance is pending (see `docs/milestone-1-status.md` for verified results and environment blockers); authentication and business operations start in later milestones
- ℹ️ Local/private development project; no production wholesalers or users

## Roadmap

1. Complete milestone 1 acceptance in a full Docker/.NET/Node environment.
2. Authentication and role-based access.
3. Inventory and product/catalog management.
4. Sales orders, retailer credit (baki) tracking, and distribution/delivery workflows.
