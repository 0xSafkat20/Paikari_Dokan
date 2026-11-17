# PaikariFlow — Project Requirements, Roadmap and Developer Handoff

**Document version:** 1.1  
**Recorded:** 16 November 2026, Asia/Dhaka  
**Working product name:** PaikariFlow  
**Document purpose:** A standalone continuity document for the project owner, another developer, or an AI assistant.  
**Distribution:** Keep this file outside the application repository and outside GitHub. Share it separately when needed.  
**Current delivery state:** Milestone 1 source prepared; acceptance gate NOT passed. Full-stack Docker Compose is now a required milestone-1 deliverable but is NOT implemented in the recorded source. No production deployment exists in the recorded work.

> This file records the selected project direction, known implementation state, required work and acceptance criteria. It does not claim that planned features are implemented. It contains no hosting quotations, revenue predictions, invented customer approvals, fixed delivery promises or project cost estimates. Unresolved business decisions are identified explicitly.

## Contents

1. [How to use this document](#1-how-to-use-this-document)
2. [Project goal and scope](#2-project-goal-and-scope)
3. [Verified progress and existing artifacts](#3-verified-progress-and-existing-artifacts)
4. [People, ownership and application permissions](#4-people-ownership-and-application-permissions)
5. [Technology and environment](#5-technology-and-environment)
6. [Architecture and module connections](#6-architecture-and-module-connections)
7. [Data model and integrity](#7-data-model-and-integrity)
8. [Business workflows and rules](#8-business-workflows-and-rules)
9. [Functional and nonfunctional requirements](#9-functional-and-nonfunctional-requirements)
10. [Milestone roadmap](#10-milestone-roadmap)
11. [Acceptance scenarios](#11-acceptance-scenarios)
12. [Deployment and operational handover](#12-deployment-and-operational-handover)
13. [Open decisions and change control](#13-open-decisions-and-change-control)
14. [Working agreement and AI handoff](#14-working-agreement-and-ai-handoff)
15. [Progress log and completion record](#15-progress-log-and-completion-record)

---

## 1. How to use this document

Read sections 2–3 before changing code. Read the next unfinished milestone, its prerequisites and its acceptance gate before implementing it.

### 1.1 Meaning of status labels

| Label | Meaning |
|---|---|
| Selected baseline | The project direction used for planning; not proof of customer validation or production readiness. |
| Implemented source | Code/configuration exists in the recorded source artifact. |
| Verified | A named check actually completed successfully. |
| Pending | Work or verification has not been completed. |
| Blocked | A recorded environment or decision prevents completion. |
| Open decision | The owner or responsible reviewer must decide; do not silently invent a value. |
| Future | Outside the first release; do not add to current work without a scope change. |

### 1.2 Source-of-truth rules

- This document governs planned scope and sequence. Executable source, manifests and lockfiles establish what the implementation currently contains.
- If the code disagrees with the plan, record the discrepancy and resolve it. Do not silently rewrite the plan to describe an accidental implementation choice.
- New explicit owner instructions take precedence; record their effect in the change log.
- Preserve the distinction between source completion, compilation, automated tests, live integration verification and customer acceptance.
- A successful build does not establish a working database connection or a passing test suite.
- Complete the current acceptance gate before claiming the next dependent milestone has started. Isolated preparatory work may be recorded separately.
- Do not infer that an old environment blocker still exists. Recheck it on the machine where work resumes.
- Do not replace this stack with a different backend or database merely to make a demo easier.
- Full-stack Docker Compose is required. Section 5.7 is the primary startup contract; earlier host-tool commands are retained only as an optional debugging path. Do not mistake the existing database-only Compose file for the completed requirement.

### 1.3 Sharing and storage

Keep this `.md` file in a separate handoff/documents folder, not under the code checkout. Do not stage, commit or upload it to GitHub. Code and technical README files can have their own version control workflow, but publishing to a remote repository is a separate action requiring the owner's instruction. This document contains no credentials. Never add passwords, access tokens, real customer records or secret configuration values to it.

When sharing, provide this file plus the current source archive or an explicitly authorized repository reference. Update the progress record first so the receiver does not mistake planned work for delivered work.

## 2. Project goal and scope

### 2.1 Goal

Build a multi-tenant inventory, sales and distribution web application for wholesalers in Bangladesh. A business must be able to buy products, receive stock, accept customer orders, reserve and deliver stock, issue invoices, collect partial/full payments, process linked returns and inspect accurate stock and customer-dues reports.

The same application must support independent customer businesses without exposing one business's data to another. Within a business, branches and warehouses organize operations and permissions.

The project serves two goals: demonstrate production-oriented C#/React/PostgreSQL development, and establish a service that can later be operated for actual businesses. Neither hiring outcomes nor sales are guaranteed by this plan.

**Name status:** PaikariFlow is a working name. Domain and trademark availability have not been checked.

### 2.2 Selected first-release boundary

| Area | Baseline |
|---|---|
| Initial niche | Electrical-goods wholesalers/distributors in Bangladesh; pilot customer not selected. |
| Application | Online responsive web application. |
| Tenant | One independent customer business. |
| Organization structure | Multiple branches and warehouses supported; first pilot size not fixed. |
| Currency | BDT only. |
| Product units | One base unit per SKU in the first release. |
| Language | English interface, Unicode business data, structure that permits later Bangla localization. |
| Time | Store event timestamps in UTC; display business dates/times using Asia/Dhaka. |
| Payments | Manually recorded cash, bank and mobile-payment references; no live payment gateway required. |
| Inventory | Transactional stock movements, reservations, costs, transfers, counts and controlled adjustments. |
| Customer balances | Invoices, payment allocations, credit notes, outstanding balances and aging. |
| Valuation | Moving weighted-average inventory cost with original dispatch-cost reversal for linked returns. Detailed costing edge cases need decision D-04. |

These boundaries originated in the blueprint and roadmap. They are not evidence of interviews with a real wholesaler. Milestone 0 must validate the business rules before live use.

### 2.3 Included capabilities

- Organizations, user memberships, permissions, branches and warehouses.
- Products, categories, units, selling prices and reorder levels.
- Suppliers, customers, addresses, payment terms and credit limits.
- Purchase orders and partial/full goods receipts.
- Opening stock, inventory ledger, sellable stock, reservations and balances.
- Sales orders, order approvals, credit checks and cancellations.
- Partial/full deliveries and delivery notes.
- Invoices, payment records, allocations, unallocated credits and customer statements.
- Customer returns, inspection, quarantine, credit notes and separate refund records.
- Warehouse transfers, count sessions and approved adjustments.
- Search, pagination, filters, printable documents, CSV imports/exports and operational reports.
- Audit history, basic tenant onboarding, manual subscription status and operational controls.
- Tests, CI, staging deployment, monitored pilot launch and recovery procedures.
- Full-stack Docker builds and Compose startup: database creation, schema migrations, backend and frontend, plus required local supporting services as those features are implemented.

### 2.4 Explicitly outside the first release

Full general-ledger accounting; supplier bills/payables; manufacturing; payroll; multi-currency; multiple unit conversions; lot/batch/expiry/serial tracking; offline sales; automated statutory filings; payment-gateway processing; dealer portal; field-sales mobile application; barcode-specific workflows; predictive replenishment; AI assistants; microservices and Kubernetes.

These may be future work, but no milestone in this document authorizes their implementation automatically. Supplier-return accounting also needs a future scope decision; the first-release return workflow here covers customer returns.

### 2.5 Meaning of a finished first release

A release is ready only when the approved purchasing-to-collection workflow works on the deployed environment, stock and customer balances reconcile, authorization boundaries hold, backups can be restored, the pilot owner approves opening balances and core workflows, and another responsible person can operate/support the system using its runbook.

## 3. Verified progress and existing artifacts

### 3.1 Reference artifacts

- Planning baseline: [Inventory_Sales_Distribution_Blueprint.pdf](https://chatgpt.com/library?file_id=libfile_935e2fcf78788191a270b4a9af439481&account_id=personal).
- Recorded source snapshot: [PaikariFlow_Milestone_1_Source.zip](https://chatgpt.com/library?file_id=libfile_2f6b9718586c8191a6e676d1153bcb93&account_id=personal).
- Source archive contains 34 source/configuration/documentation files. Its ZIP integrity check passed when created.

These links may require the owner's account access. For an external developer, send the actual exported files separately. This plan is intentionally understandable without opening those links.

### 3.2 Recorded milestone-1 implementation

| Item | Last recorded state |
|---|---|
| Local Git repository and solution | Created as PaikariFlow; no external Git remote configured or pushed. |
| API | ASP.NET Core liveness endpoint and database/schema readiness endpoint implemented. |
| Database | EF context, schema marker and initial migration generated; migration not applied to live PostgreSQL. |
| Frontend | React/TypeScript status screen implemented as source; loading, retry, unavailable and degraded states included. |
| Local infrastructure | Database-only PostgreSQL Compose configuration and example environment file included. API/frontend images and full-stack orchestration remain to be implemented. |
| Developer workflow | PowerShell commands, README, scope notes, tests and GitHub Actions workflow included. |
| Backend restore | Passed using cached dependencies after aligning EF Core package versions. |
| Backend/test-project build | Passed with zero warnings and zero errors on the last recorded build. |
| API tests | Three cases exist; execution did not produce a passing result. Do not mark them passed. |
| Compose parsing | Passed. |
| PowerShell and JSON checks | Passed; Vite configuration JavaScript syntax checked. |
| Frontend installation/build | Unverified; registry access failed. Frontend lockfile not yet generated. |
| Database connectivity | Unverified. |
| Browser workflow | Unverified. |
| Remote CI | Not run. |
| ChatGPT project/sidebar creation | Not completed by the prior tool attempts. |

### 3.3 Historical blockers, not universal conclusions

The prior Windows environment reported:

1. Application Control blocked execution of `Api.dll` with error `0x800711C7`.
2. A local HTTP smoke request was refused by socket access restrictions.
3. npm registry lookup failed with `ENOTFOUND registry.npmjs.org`.
4. Docker's Linux engine pipe was unavailable; launching Docker Desktop did not make it available.
5. The app project controls failed, so sidebar project creation could not be confirmed.

Do not disable device protections to bypass a restriction. Use an approved development environment or resolve the policy with its administrator. Recheck package access and Docker availability in the current environment. The Windows path recorded earlier is not portable and must not be treated as the receiver's project location.

### 3.4 Immediate next task

Resume **M01 implementation and verification**, not M02 feature development: obtain the existing source, implement the full-stack Docker contract in section 5.7, then build/start the stack and verify the browser, API, migrated database and tests. Preserve completed source work. Reconcile unresolved M00 decisions before introducing dependent business rules.

## 4. People, ownership and application permissions

### 4.1 Delivery responsibilities

These are responsibilities, not claims that a team has been hired. One person may perform several roles, but record who is accountable for each release.

| Responsibility | Required output |
|---|---|
| Project owner/product reviewer | Approve scope, resolve business-policy decisions, select pilot, accept release behavior. |
| Backend developer | Domain rules, API contracts, persistence, transactions, authorization and integration tests. |
| Frontend developer | Accessible screens/forms, API integration, state/error handling and browser tests. |
| Reviewer/QA responsibility | Reproduce acceptance scenarios, review changes and record defects/results. |
| Deployment/operator responsibility | Environments, secrets, migrations, backups, monitoring and incident response. |
| Pilot business representative | Verify actual workflow, opening stock/dues, document formats and staff usability. |

No personal assignments are currently recorded. Use the milestone task record to assign owners when work is shared.

### 4.2 Application actors

| Actor | Intended authority | Required restriction |
|---|---|---|
| Platform operator | Provision/suspend tenants and maintain plan status. | No routine access to customer business records. Any future support access needs a separate controlled design. |
| Business owner | Manage the tenant, memberships, business settings and reports. | Cannot access another tenant. |
| Manager | Review/approve permitted operational documents, credit overrides and adjustments. | Tenant/branch scope and approval limits apply. |
| Purchasing user | Maintain permitted suppliers and draft purchase orders. | Posting/approval requires assigned permission. |
| Warehouse user | Receive, pick, dispatch, transfer and count assigned stock. | Cannot change arbitrary financial records or stock balances directly. |
| Sales user | Create orders and inspect authorized stock/customer data. | Cannot bypass stock or credit rules. |
| Collections user | Record payments, allocations and authorized corrections. | Cannot erase posted financial history. |
| Auditor | Read permitted records and audit history. | No mutations. |

Implement permissions separately from role names. Examples: `purchase.approve`, `inventory.receive`, `inventory.adjust.approve`, `sales.approve`, `delivery.post`, `invoice.post`, `payment.post`, `credit.override`, `audit.read`. This is a permission-design starting set, not an existing implementation. Final grants and segregation rules are decision D-02.

## 5. Technology and environment

### 5.1 Selected stack versus exact source pins

The versions below describe the recorded project baseline. They are not a fresh claim about the newest or safest release. Review support, advisories and compatible patches before deployment; record any upgrade and regenerate lockfiles.

| Component | Selected family | Recorded milestone-1 source |
|---|---|---|
| Backend language/runtime | C# 14 / .NET 10 | SDK `10.0.404` in `global.json`; `net10.0`; latestPatch roll-forward. |
| Web backend | ASP.NET Core 10 | Minimal API with OpenAPI package `10.0.14`. |
| ORM | EF Core 10 | Relational and Design packages `10.0.4`, aligned with cached dependencies. |
| PostgreSQL EF provider | Npgsql EF 10 | `10.0.3`. |
| Migration CLI | dotnet-ef 10 | Local tool manifest `10.0.4`. |
| Database | PostgreSQL 18 | Compose image `postgres:18`; deployment digest not yet pinned. |
| Container workflow | Docker Engine/Desktop with Linux containers and Docker Compose v2 | Full-stack build/start is required; only database Compose is implemented in the recorded source. Record the tested Engine/Compose versions at acceptance. |
| Frontend | React 19.2 + TypeScript 5.9 | React/ReactDOM `19.2.0`; TypeScript `5.9.3`. |
| Build tool | Vite 8 | `8.0.0`. |
| Frontend types | React types | `@types/react` and `@types/react-dom` `19.2.0`. |
| JavaScript toolchain | Node.js 24 LTS + npm | Node `v24.21.0` and npm `11.19.0` were observed in the previous environment. |
| API tests | xUnit + ASP.NET test host | xUnit `2.9.3`, VS runner `3.1.4`, Test SDK `17.14.1`, MVC Testing `10.0.14`. |
| Planned browser tests | Playwright | Not installed/pinned in the recorded source. |
| Planned frontend helpers | React Router, TanStack Query, React Hook Form, Zod | Not installed in the starter; add only as required and lock compatible versions. |
| Automation | GitHub Actions configuration | Written; remote repository and CI execution absent. |

EF Core's earlier package mismatch was corrected by aligning runtime/design/tooling with locally available dependencies. This is not evidence that release security review is complete.

### 5.2 Development prerequisites

- Primary full-stack path: approved machine with Docker Engine/Desktop, Linux containers and Docker Compose v2. Host-installed .NET, Node and PostgreSQL must NOT be required for running the containerized application.
- Optional host-debugging path: install the pinned .NET SDK and Node locally.
- Git, editor/IDE, terminal and a PostgreSQL inspection client.
- Access to the required NuGet/npm/container registries.
- Full-stack local entry point to implement: `http://127.0.0.1:8080` (configurable host port). Database and API remain internal by default.
- Optional host-debugging ports in the existing starter: API 5080, frontend 5173 and PostgreSQL 5432.
- Separate local/test/staging/production databases and credentials; no production data in development fixtures.
- Environment secrets stored outside source control.
- Synthetic seed records for at least two tenants once M02 is implemented.

### 5.3 Existing repository structure

| Path | Purpose |
|---|---|
| `PaikariFlow.slnx` | .NET solution. |
| `global.json` | SDK version policy. |
| `src/Api` | Entry point, HTTP endpoints, current EF context and database readiness probe. |
| `src/Modules` | Reserved module area; currently explanatory documentation. |
| `src/Worker` | Reserved for background jobs; not yet an executable worker. |
| `web` | React application. |
| `tests/Api.Tests` | API contract tests. |
| `infra` | Infrastructure documentation. |
| `scripts/dev.ps1` | Existing local development tasks. |
| `compose.yaml` | Currently database-only; must become the full-stack local runtime definition in M01. |
| `.config/dotnet-tools.json` | Local EF CLI tool manifest. |
| `.github/workflows/ci.yml` | CI configuration. |
| `docs` | Source-level scope/status notes; this standalone handoff stays outside the repo. |

### 5.4 Existing Windows startup commands — optional host-debugging path

Run from the extracted `PaikariFlow` code directory. Inspect scripts before executing them. These commands describe the recorded database-only starter and remain useful for host debugging; section 5.7 defines the required full-stack Docker replacement. Update the scripts when changing Compose so the two paths remain explicit and do not start duplicate API/frontend processes.

```powershell
Copy-Item .env.example .env
# Edit .env: replace the example POSTGRES_PASSWORD before starting PostgreSQL.
./scripts/dev.ps1 restore
./scripts/dev.ps1 db
./scripts/dev.ps1 migrate
./scripts/dev.ps1 api
```

In another terminal, from the same directory:

```powershell
./scripts/dev.ps1 web
```

Then open `http://127.0.0.1:5173` and run checks from another terminal:

```powershell
./scripts/dev.ps1 test
./scripts/dev.ps1 smoke
```

The script loads the local database password from `.env`, sets a project-local .NET CLI home and uses `npm.cmd`. It is a Windows workflow, not a Bash script. Do not overwrite an existing `.env` or delete a PostgreSQL volume to resolve an authentication problem. An initialized volume retains its database credentials.

### 5.5 Cross-platform equivalent — optional host-debugging path

Configure `ConnectionStrings__Database` privately in the current shell to match the local database. The value must never be pasted into this handoff. Restore .NET packages and tools, then run:

```bash
dotnet restore --locked-mode
dotnet tool restore
docker compose up -d --wait
dotnet ef database update --project src/Api
dotnet run --project src/Api --no-launch-profile --urls http://127.0.0.1:5080
```

In `web`, run `npm install` for the first successful install because the recorded archive has no frontend lockfile. Review and preserve the generated `package-lock.json`; use `npm ci` thereafter. Run `npm run dev`, and separately `npm run build`. These commands require registry access and an appropriate `.env` for Compose.

### 5.6 Existing API contract

| Endpoint | Current meaning |
|---|---|
| `GET /health/live` | HTTP 200 when the process can respond; does not claim database readiness. |
| `GET /api/v1/status` | HTTP 200 only if PostgreSQL connects, no known migrations remain pending, and the marker is valid; otherwise HTTP 503/degraded. |
| `GET /openapi/v1.json` | Available only in Development environment. |

The React development proxy forwards `/api` and `/health` to API port 5080. Production routing is a separate deployment task. A mocked ready response in a contract test is not a verified real PostgreSQL connection.


### 5.7 Required full-stack Docker workflow

**Owner-requested requirement:** After one-time local configuration, the project must build and start its complete implemented stack through Docker Compose. It must not require separately launching a host API, frontend development server or database, or manually creating tables.

**Implementation status:** Planned in this update. The archived starter still contains only a PostgreSQL service. Updating this plan does not create Dockerfiles, implement containers or verify startup.

#### 5.7.1 Exact startup experience to deliver

Prerequisites: Docker is installed and running with Linux containers, a compatible Compose v2 plugin is available, required image/package registries are reachable for a first build, and the selected web port is free. On a clean machine, source files must be available locally.

One-time preparation:

1. Extract/open the code directory.
2. Copy `.env.example` to `.env` only if no local configuration exists.
3. Set the required local credentials and configurable web port described by that file. No hidden manual database setup is allowed.
4. Keep `.env` outside version control. Missing required configuration must fail clearly before startup.

Primary command, from the code directory:

```bash
docker compose up --build -d
```

Equivalent two-step command:

```bash
docker compose build
docker compose up -d
```

`docker compose build` builds application images; it does not start the application. `docker compose up` creates/starts the configured services. Use `--build` or rebuild first after source changes. In foreground mode, `docker compose up --build` also displays service logs.

Expected local result: open **http://127.0.0.1:8080**, or the configured host port, and reach the React application with API/database readiness visible. A returned detached-start command alone is not evidence that the application is healthy.

No .NET SDK, Node/npm installation or PostgreSQL server is required on the host for this path: build stages contain the necessary SDK/tooling, and the runtime services run in containers. Initial builds can still require network downloads. Docker cannot manufacture credentials for external production services or resolve registry/network restrictions.

#### 5.7.2 Services and responsibility

| Compose service | Required behavior | Delivery |
|---|---|---|
| `db` | PostgreSQL 18; initialize the named application database/user on an empty data volume using configured local credentials; persist data. | M01 |
| `migrate` | One-shot schema migration runner built from the same source release; wait for healthy database; apply pending EF migrations; exit 0 only on success. | M01 |
| `api` | Published ASP.NET Core runtime; connect to `db` over internal networking; start only after successful migration; expose real readiness. | M01 |
| `web` | Multi-stage React build served by an HTTP server/reverse proxy, with SPA route fallback and same-origin `/api` forwarding to `api`. Publish the local browser port. | M01 |
| `mail` | Local SMTP capture with an inspectable inbox when invitations/password reset are implemented. No real paid email account required for local testing. | M02 |
| `storage` / `storage-init`, if needed by selected adapter | Local private-file/object-storage service or volume-backed adapter; idempotent private-container/bucket initialization where required. Provider/adapter must be chosen and recorded before implementation. | M12 |
| `worker` | Actual durable-job executable using the same tenant/data model; starts after migration and required dependency initialization. Not a placeholder process. | M12 |

All services essential to the features delivered at a given milestone must start through the default full-stack command. Optional debug/admin/test tools may use Compose profiles, but normal application functionality must not depend on remembering an undocumented profile.

Do not require Redis, RabbitMQ or other unselected infrastructure just because Docker is available. Containerize required services as the project grows. A single Docker image does not contain the entire independent stack; Compose coordinates the application images and database/support containers.

#### 5.7.3 Files to implement in the code repository

- Backend multi-stage Dockerfile: restore/build with the selected .NET SDK, publish the API and use the matching ASP.NET runtime for the final image.
- Frontend multi-stage Dockerfile: restore locked npm dependencies, typecheck/build React and serve compiled assets; do not run Vite's development server as the release-like default.
- Migration image/build target or equivalent one-shot executable: EF migration bundle or dedicated runner generated from the same source. Choose and document one implementation; runtime startup must not download EF tools.
- `compose.yaml`: service builds/images, internal network, environment mapping, dependencies, healthchecks, volumes and local port binding.
- HTTP-server/proxy configuration: serve SPA routes; route `/api` and the intended health endpoints to the API without rewriting their meaning.
- `.dockerignore`: exclude secrets, host build outputs, Git metadata, local caches and node_modules while retaining source and lockfiles needed to build.
- Updated `.env.example`: document names/purposes, safe non-secret defaults and which values the user must provide. No reusable administrative password.
- Updated README, scripts and CI: full-stack path first; optional host-debugging instructions separately identified.

Pin tested compatible image versions; pin production image digests at release. Confirm healthcheck tools actually exist in the final images. Do not add a healthcheck that assumes curl or a shell is installed when it is not.

#### 5.7.4 Startup and migration contract

1. Compose prepares the project network and named volumes.
2. `db` initializes only an empty PostgreSQL volume and exposes a real database healthcheck.
3. `migrate` depends on `db` with `condition: service_healthy`.
4. `api` depends on `migrate` with `condition: service_completed_successfully`; it must not silently continue after failed migration.
5. `web` waits for API health for initial startup. Later `worker` also waits for successful migration and its required services.
6. APIs/workers handle later database outages with bounded retries and honest readiness; initial dependency order is not continuous availability supervision.

Use PostgreSQL initialization for database/user creation and EF migrations for application tables, indexes, constraints and the schema marker. Do not maintain a separate competing SQL schema bootstrap.

The one-shot migration service must use the release's migrations and history table. Configure/test normal restarts and source upgrades so the correct migration run is completed before the new app release serves traffic. Re-running on an up-to-date database must be safe. A migration error must leave a visible nonzero exit status and prevent dependent startup; do not loop blindly with `restart: always`.

For a single local Compose project, keep one migration runner. Prevent concurrent migration runners against the same database if multiple deployment invocations are possible. Container recreation must not reset the schema or insert duplicate seed records.

Automatic schema setup is not automatic business-data creation. At M01, the existing schema marker is enough. At M02, any owner bootstrap must be explicitly configured, idempotent and have no hard-coded default credential. Synthetic demo tenants/transactions must be opt-in and impossible to seed silently in production.

#### 5.7.5 Networking, configuration and persistence

- Inside containers, use service names such as `db` and `api`, not host loopback, to reach other services.
- Browser requests use relative `/api` URLs through the web proxy; the browser cannot resolve Compose-only service names.
- The API listens on the container interface required by the proxy; internal port configuration must agree with healthchecks and proxy targets.
- Publish only the local web entry point by default, bound to host loopback. Database/API host ports belong in an explicit developer override if needed.
- Use the PostgreSQL 18 data mount layout supported by the selected image; the recorded starter mounts its named data volume at `/var/lib/postgresql`. Verify data survives recreation using the exact final image.
- Persist database data, later file storage and authentication data-protection keys in appropriate named volumes or deployed managed storage.
- Build images without database passwords or production secrets. Supply runtime secrets/configuration through the documented environment/secret mechanism.
- Running `docker compose down` and starting again must preserve named-volume data. `docker compose down -v` is destructive and must never be part of normal startup/update instructions.
- Changing an environment password does not automatically rotate credentials in an initialized database. Document a deliberate credential rotation procedure.
- Volumes provide persistence, not backup; keep the separate backup/restore requirements in section 12.

#### 5.7.6 Lifecycle and troubleshooting commands

```bash
docker compose config --quiet
docker compose build
docker compose up -d
docker compose ps -a
docker compose logs --tail=100 migrate api web
docker compose stop
docker compose start
docker compose down
```

Run these only after supplying valid local configuration. `config --quiet` validates configuration without printing interpolated secrets. `ps -a` includes the one-shot migration service, which should be exited successfully, not permanently running. `start` resumes existing stopped containers; it does not rebuild images or provision a new release.

If migration fails, inspect its sanitized logs and repair the cause before retrying. Do not delete volumes to make a failed migration appear successful. Container health, browser behavior and real database connectivity must all be checked. Keep a documented, verified smoke-check command that exits nonzero if the stack is degraded.

#### 5.7.7 Required Docker acceptance checks

- Fresh source checkout/extraction, empty test volumes, configured local secrets: `docker compose build` followed by `docker compose up -d` builds/starts the entire implemented stack.
- `docker compose up --build -d` supports the same result as one command.
- Application starts without host-installed .NET, Node/npm or PostgreSQL; no manual table creation or separate host process launch.
- Database schema is created by migration; migration exit code is zero; API reports connected/current; browser calls the real backend.
- A failed migration blocks new dependent services and reports an actionable error.
- Repeat startup and rebuild/recreation without duplicating schema markers, users or business records.
- Stop/remove containers without volume deletion, start again and verify saved synthetic data persists.
- Apply a new reviewed migration to an existing test volume and confirm data survives and new code matches schema.
- Stopping the database produces degraded readiness, not fake success; recovery behavior is verified.
- Frontend direct navigation to a nested route works, API requests stay same-origin, and private services are not unintentionally published.
- All required later worker/mail/storage services join the same default startup workflow when introduced.

Record the tested Docker Engine/Compose versions and host architecture. Run these checks in CI or another approved environment with real Docker execution; parsing Compose is not equivalent to passing them.

#### 5.7.8 Production distinction and documentation references

The full-stack one-command requirement is for a reproducible local/private environment after configuration. Production uses built/pinned artifacts, real external credentials, TLS/domain configuration, least-privilege database roles and a controlled migration/release job as specified in section 12. Do not apply unattended destructive migrations or demo seeding in production.

Compose cannot purchase a domain, configure an external email account, supply a production secret or guarantee hosting capacity. These remain explicit deployment prerequisites, not silently provisioned services.

Official command/startup references checked for this update:
- [Docker Compose build](https://docs.docker.com/reference/cli/docker/compose/build/)
- [Docker Compose up](https://docs.docker.com/reference/cli/docker/compose/up/)
- [Compose startup order and dependency conditions](https://docs.docker.com/compose/how-tos/startup-order/)

## 6. Architecture and module connections

### 6.1 Baseline

Use a modular monolith: one deployable backend application with explicit module boundaries and one PostgreSQL database. React calls the backend through same-origin HTTPS in deployed environments. Private object storage and a background worker are added when the scheduled milestone needs them.

Keep business decisions in application/domain services; controllers translate HTTP requests/responses. React must not be the sole authority for inventory, totals, permission checks or state transitions.

### 6.2 Module ownership

| Module | Owns | Required interaction |
|---|---|---|
| Identity/Tenancy | Organizations, users, memberships, permission/branch context | Supplies authenticated scope to every operation. |
| Catalog | Products, categories, units, suppliers, customers | Validated references used by purchasing and sales. |
| Purchasing | Purchase orders and goods receipts | Calls Inventory receipt posting. |
| Inventory | Movements, balances, reservations, stock cost and inventory state | Provides receive/reserve/release/dispatch/transfer/adjust operations. |
| Sales | Orders and deliveries | Requests inventory operations and customer credit checks. |
| Billing | Invoices, payments, allocations, credits/refunds and receivables | Creates invoices from eligible delivery quantities; supplies exposure/balance queries. |
| Reporting | Authorized read queries and exports | Reads posted business records without changing their balances. |
| Platform operations | Tenant setup and subscription status | Provisioning, lifecycle control and audited administration. |

An order must not directly overwrite `StockBalance`. It calls the Inventory application operation. A payment does not change stock. An invoice does not independently create a delivery. Shared database transactions may span collaborating modules when atomic consistency requires it.

### 6.3 API and UI conventions to implement

- Version business endpoints under `/api/v1`; the only implemented business-neutral endpoint there is currently `status`.
- Maintain endpoint request/response definitions in OpenAPI as features are built.
- Server validates every command; use clear validation errors and problem responses without stack traces or secrets.
- Use paginated lists and stable ordering; agree maximum page size before implementing list endpoints.
- Use concurrency tokens for editable drafts; reject stale edits rather than overwrite another user's work.
- Business action endpoints explicitly approve/post/cancel; document allowed transitions.
- For posted operations, persist idempotency keys scoped to tenant/operation. Store a request fingerprint; a repeated key with conflicting content must fail rather than silently reuse a different action.
- UI must support loading, empty, success, validation, permission, conflict and connection-failure states.
- Disabling a button is usability, not authorization or duplicate prevention.
- Final displayed amounts come from the backend; UI previews must not override posted totals.

### 6.4 Background work

For notifications/imports/exports introduced in M12, commit an outbox record together with the originating transaction. A worker processes durable work with retries, deduplication and failure visibility. Do not claim exactly-once network delivery; make handlers safe to repeat. Each job must carry validated tenant context. Do not cache or export one tenant's data under a key accessible to another.

## 7. Data model and integrity

Only `SystemMetadata` and its migration are implemented in the recorded starter. The following is the required conceptual model for later milestones, not a claim that these tables exist.

| Entity group | Required relationships/data |
|---|---|
| Tenant, Branch, Warehouse | Branch belongs to tenant; warehouse belongs to authorized branch/tenant. |
| User, Membership, Role/Permission, BranchAccess | User may join a tenant only through verified membership; permissions evaluated in current tenant. |
| Product, Category, Unit | Tenant-scoped SKU, base unit, active/archive state, price, reorder level. |
| Supplier, Customer | Tenant-scoped contacts/addresses; customer payment terms and credit limit. |
| PurchaseOrder, PurchaseOrderLine | Supplier/product references; ordered quantity, receipt progress, approval data. |
| GoodsReceipt, GoodsReceiptLine | References eligible purchase lines, warehouse, quantity and cost. |
| InventoryMovement | Tenant, product, location/state, quantity, cost, source document/line, timestamp and actor. |
| StockBalance | Transactionally maintained projection by tenant, warehouse, product and relevant stock state. |
| Reservation | Sales line, warehouse/product, reserved/released/dispatched quantities and lifecycle. |
| SalesOrder, SalesOrderLine | Customer, quantity, price/discount snapshots, approval and fulfillment progress. |
| Delivery, DeliveryLine | References approved sales lines/reservations; dispatch quantities and costs. |
| Invoice, InvoiceLine | References eligible deliveries; document number, due date and financial snapshots. |
| Payment, PaymentAllocation | Receipt/method/reference, amount; allocation links to invoices. |
| Return, ReturnLine, CreditNote, CreditApplication, Refund | Original delivery/invoice references, inspection, eligible quantity, applied credit/refund history. |
| Transfer, TransferLine, CountSession, Adjustment | Source/destination, transit/receipt progress, counted quantities, approvals and reasons. |
| AuditEvent | Actor, tenant, action, entity, time, reason and permitted before/after information. |
| Outbox/Job, Attachment, Subscription | Durable jobs, private-file ownership, tenant lifecycle/renewal status. |

### 7.1 Cross-cutting persistence rules

- Business records carry tenant ownership; use tenant-aware foreign keys/constraints to block cross-tenant references as well as query filtering.
- UUID identifiers are the selected business-entity baseline; the current schema marker uses an integer key and is not a customer business record.
- Uniqueness must be scoped correctly: tenant + SKU, tenant + document identifier, tenant + idempotency scope/key.
- Add indexes from actual query patterns: tenant/warehouse/product, tenant/status/date and tenant/customer/due date.
- Maintain schema changes as reviewed EF migrations. Do not rely on manual production table edits.
- Archive referenced master data; do not cascade-delete posted history.
- Posted lines retain commercial values needed to reproduce the document after current prices/settings change.
- Store event times in UTC; define business-date and period-close handling explicitly.
- Record opening stock and receivables as identifiable, approved import/posting sources.
- Keep original document references through reversals, returns and credits.

### 7.2 Numeric representation

Use C# `decimal` and PostgreSQL `numeric` for business quantities/amounts. Blueprint precision choices are quantity `numeric(18,3)`, unit price `numeric(18,4)` and posted document amount `numeric(18,2)`. Validate product-specific quantity rules: a SKU sold as pieces may require integer quantities even though the storage supports decimals. Do not silently round invalid quantities.

The exact monetary rounding, discount ordering, tax basis and cost allocation behavior require D-03/D-04. Define JSON decimal representation and client parsing in the API contract; do not use frontend floating-point totals as authoritative calculations.

## 8. Business workflows and rules

### 8.1 Purchasing and receipt

1. Purchasing user selects supplier and products and saves a draft order.
2. Authorized reviewer approves it according to the agreed policy.
3. Warehouse user records actual received quantities against eligible order lines.
4. Posting a receipt atomically records the receipt, inventory movements and balances/cost.
5. Remaining quantity stays open until received or explicitly closed according to policy.

Creating or approving a purchase order does not create stock. A duplicate receipt request must not post twice. Over-receipt rules are D-05; do not silently accept excess quantities.

### 8.2 Stock vocabulary

- **On-hand:** physical quantity in a warehouse/state.
- **Sellable on-hand:** physical quantity permitted for sale, excluding quarantine.
- **Reserved:** active quantity committed to approved sales fulfillment.
- **Available:** sellable on-hand minus active reservations.
- **In transit:** dispatched for a warehouse transfer but not yet received at its destination; not available for sale.
- **Movement ledger:** history explaining why quantities/costs changed.
- **Balance projection:** current state maintained consistently with movements and reservation state.

Stock reservations must use a conditional update or row lock in a database transaction. Lock multiple product rows in a stable order and handle retriable concurrency failures. No negative availability or overselling may be introduced through racing requests, adjustments or returns.

### 8.3 Sales, reservation and credit exposure

1. Sales user selects customer, products and quantities.
2. Backend calculates and snapshots prices and other commercial inputs.
3. Approval checks permission, available stock and applicable credit policy.
4. Approved available quantities receive reservations; unavailable quantities have an explicit backorder/blocked state.
5. Cancellation releases only outstanding reservations and retains history.

Credit exposure includes outstanding receivables and approved uninvoiced commitments. Do not count the same commitment twice during dispatch/invoicing transitions. D-06 determines the exact limit policy and override authority. M06 introduces the interface; full financial exposure is connected in M09. No production-ready credit-control claim is allowed before then.

### 8.4 Delivery and invoicing

1. Warehouse prepares delivery against an approved order and its eligible reservations.
2. Partial delivery is supported; remaining quantities remain explicitly tracked.
3. Posting dispatch atomically reduces sellable on-hand and the matching reservation, records movement/cost and marks delivered quantities.
4. Invoice creation uses eligible delivered quantities only and prevents duplicate billing of the same quantity.
5. Invoice number, due date and monetary snapshots are saved with the posting.

Example with zero other stock movements: receive 100, reserve 20, dispatch 12. On-hand is 88, reserved is 8, available is 80. Creating an invoice for those 12 does not deduct stock again.

### 8.5 Collection and allocation

Record a payment once, then allocate it to one or more invoices within the same tenant/customer relationship. Support partial payments. Retain excess as unallocated customer credit instead of allowing an invoice's balance to become accidentally negative.

`Outstanding = invoice total - valid allocated payments - applied credit amounts`.

Payment reversals must undo or unallocate dependent allocations through a controlled operation. Restrict allocations to valid available payment/credit amounts; concurrent allocations cannot spend the same payment twice. Payment method/reference is evidence of a manually recorded payment, not confirmation from a bank/payment provider.

### 8.6 Returns, quarantine, credits and refunds

Return lines reference actual original deliveries. Return quantity cannot exceed delivered quantity less previous accepted returns. Inspection decides whether stock becomes sellable or quarantined. Restore inventory cost using the original dispatch cost for linked returns, consistent with the costing policy.

A physical return, a credit note and a refund are related but distinct actions. A credit reduces eligible receivables/customer balance; a refund records money returned. Prevent the same credit from being both applied and refunded twice. A damaged return must not increase sellable availability. Invoice cancellation/credit policy requires D-07.

### 8.7 Transfers and counts

A posted transfer dispatch removes source sellable stock and creates in-transit stock. Destination receipt removes transit and increases destination stock. Partial receipt, discrepancies and damaged goods must remain traceable; completion must not manufacture quantity.

A count session records observations and a reconciliation point. Define whether movements are frozen or reconciled across a count cutoff before implementation. Approved differences produce adjustment movements with reasons. A negative adjustment cannot leave reservations exceeding sellable stock; it must be blocked or resolved through an authorized exception workflow.

### 8.8 Posting, edits and reversals

Drafts can be edited subject to concurrency and permissions. Approval permits an action; posting commits operational/financial effects. Documents have workflow-specific status sets; do not force every document into one generic enum. Reject invalid transitions server-side.

Posted documents are not directly edited/deleted. Correct them with linked, authorized reversals/credits and preserved history. Cancellation is for eligible unposted/outstanding work. D-08 controls backdating, closed periods and document-number policy.

### 8.9 Atomicity and external effects

Receipt, dispatch, payment allocation and other consistency-critical commands must commit their related document/ledger/balance changes together or roll back together. File uploads, messages and email are external effects; design retries/cleanup without pretending they are part of a PostgreSQL transaction. Keep operation outcomes and audit events traceable.

## 9. Functional and nonfunctional requirements

### 9.1 Requirement register

| ID | Required capability | Delivery milestone |
|---|---|---|
| FR-01 | Full-stack Docker build/start, database/schema initialization, reproducible local foundation, real status endpoint and connection screen | M01 |
| FR-02 | Identity, tenant membership, branch scope and permissions | M02 |
| FR-03 | Product/supplier/customer management with validation and archive | M03 |
| FR-04 | Inventory ledger, opening stock and reconciled balance | M04 |
| FR-05 | Purchase orders, approval and partial/full receipts | M05 |
| FR-06 | Sales orders, transactional reservations and cancellation | M06 |
| FR-07 | Partial/full deliveries and printable notes | M07 |
| FR-08 | Delivery-linked invoices and customer dues | M08 |
| FR-09 | Payments, allocations, customer statements and integrated credit checks | M09 |
| FR-10 | Linked returns, quarantine, credit notes and controlled refunds | M10 |
| FR-11 | Warehouse transfers, counts and approved adjustments | M11 |
| FR-12 | Reports, import validation, exports and durable jobs | M12 |
| FR-13 | Tenant onboarding, subscription lifecycle and staging operations | M13 |
| FR-14 | Release checks, performance/security/recovery evidence | M14 |
| FR-15 | Pilot cutover, user training and documented acceptance | M15 |

### 9.2 Security requirements

- ASP.NET Identity with secure HttpOnly cookies for a same-origin deployed application; protect mutating requests from CSRF.
- Authenticate membership when establishing tenant context. Never trust a submitted TenantId by itself.
- Enforce permissions on every endpoint, service operation, report, file and background job.
- Invitations and reset tokens must expire; implement login throttling and administrative MFA before production access.
- Tenant query scoping and tenant-aware constraints are required. PostgreSQL row-level security is optional defense in depth requiring its own tested design.
- Private uploads: ownership, permitted type/size, controlled access and expiring download links. Scanning/retention policy must be resolved for the chosen upload use case.
- Use a dedicated secret store for deployed credentials. Redact sensitive data from logs and error responses.
- Persist/protect authentication data-protection keys across releases/instances.
- Audit privileged actions and corrections. Record support-access policy before enabling support impersonation or cross-tenant inspection.
- No real customer data in public demos or unapproved test environments.

### 9.3 Reliability, usability and operations

- Database constraints and transactions protect stock and monetary invariants.
- Critical retries are idempotent; background failures are visible and recoverable.
- Use accessible labels, keyboard navigation and visible focus; do not rely on color alone for status.
- Provide actionable validation and conflict messages, loading states and confirmation for consequential postings.
- Keep app/data migrations reproducible. Backups must be restored in rehearsal, not merely configured.
- Health, error-rate, latency, job failure and storage/database capacity must be observable before pilot launch.

### 9.4 Previously selected targets, not measured achievements

The blueprint set these planning targets. They are not customer SLAs, costed commitments or proven results:

| Target | Verification needed |
|---|---|
| Common paginated API p95 below 500 ms with 10,000 SKUs, 100,000 movements and 25 concurrent users | Record endpoint mix, test duration, hardware, data distribution and results in M14; owner confirms suitability. |
| 99.5% monthly availability | Define measurement/exclusions and monitoring; do not promise contractually without owner/operator agreement. |
| RPO at most 1 hour; RTO at most 4 hours | Verify chosen backup/PITR capability and timed restore. Daily backup alone does not establish one-hour RPO. |
| 30-day backup retention | Confirm provider support and owner retention policy before deployment. |

No dates or effort estimates are assigned here. Sequence and acceptance evidence govern progression; actual scheduling is established after the environment and team are known.

## 10. Milestone roadmap

### 10.1 Sequence and current states

| Milestone | Depends on | Current recorded state |
|---|---|---|
| M00 Business rules and scope | None | Planning baseline exists; real-customer validation and open decisions pending. |
| M01 Running foundation | M00 technical scope | Source prepared; acceptance blocked/unverified. |
| M02 Identity and tenancy | M01 | Not started. |
| M03 Master data | M02 | Not started. |
| M04 Inventory foundation | M03 | Not started. |
| M05 Purchasing and receipt | M04 | Not started. |
| M06 Sales and reservations | M05 | Not started. |
| M07 Delivery | M06 | Not started. |
| M08 Invoicing | M07 | Not started. |
| M09 Collection and credit checks | M08 | Not started. |
| M10 Returns and credits | M09 | Not started. |
| M11 Transfers and counts | M04 and M10 in the selected sequence | Not started. |
| M12 Reports/imports/jobs | M11 | Not started. |
| M13 Onboarding and staging | M12 | Not started. |
| M14 Release hardening | M13 | Not started. |
| M15 Pilot and handover | M14 | Not started. |

### 10.2 Common completion gate for every milestone

- Relevant prerequisite decisions are resolved, or the affected task remains explicitly blocked.
- Database migration, application logic, API and UI work together for the feature where applicable.
- Normal path and meaningful failure/permission/concurrency paths are tested.
- Tenant and branch access are enforced server-side.
- Required build/typecheck/tests pass, with command and result recorded.
- Draft/posting/duplicate-request behavior is demonstrated where relevant.
- User-facing errors are understandable; no secrets leak.
- Documentation, progress state and known limitations are updated.
- Reviewer can reproduce the outcome from the identified source revision/archive.
- Required staging checks pass once staging exists. Earlier milestones use the local test environment.

### M00 — Confirm scope and business rules

**Goal:** Turn the selected business idea into explicit inputs and acceptance examples.

**Tasks**
- [ ] M00-01 Review this scope with the owner; distinguish first release from future work.
- [ ] M00-02 Select a pilot/contact and collect anonymized examples of purchase orders, delivery notes, invoices, payment records and stock sheets when available.
- [ ] M00-03 Resolve approval roles, tax/rounding, units, credit exposure, returns, cost calculation and opening-data policy through the decision register.
- [ ] M00-04 Sketch the main screens and conceptual relationships.
- [ ] M00-05 Define a synthetic purchase-to-collection example and its expected values at each stage.
- [ ] M00-06 Assign task/review responsibilities and record unresolved items.

**Output:** Scope, permissions matrix, decision log, screen sketches, entity diagram and accepted examples.

**Gate:** Another developer can explain the workflow and knows which rules are fixed versus unresolved. Do not invent customer approval when no pilot has reviewed it.

**Connects to:** All subsequent milestone acceptance criteria.

### M01 — Make the foundation run end to end

**Goal:** Reproducible full-stack Docker Compose startup and React → ASP.NET API → PostgreSQL communication with verified schema readiness.

**Tasks**
- [x] M01-01 Create source layout, local Git initialization, solution and initial version pins.
- [x] M01-02 Implement liveness/readiness endpoints, EF context and schema marker migration.
- [x] M01-03 Prepare React status screen and same-origin development proxy.
- [x] M01-04 Prepare Compose, local scripts, README, contract tests and CI configuration.
- [x] M01-05 Compile API and test project; last recorded build had no warnings/errors.
- [ ] M01-06 Restore frontend packages, generate/review lockfile and pass typecheck/build.
- [ ] M01-07 Start PostgreSQL; apply migration against a clean database; confirm migration can be applied repeatedly without duplicate schema effects.
- [ ] M01-08 Run API tests and real readiness smoke check; test database unavailable/recovered states.
- [ ] M01-09 Inspect UI in a browser at desktop and narrow widths; confirm loading/retry/error behavior against the actual API.
- [ ] M01-10 Reproduce setup from a clean source extraction; record results. Remote CI remains pending until a remote is authorized/configured.
- [ ] M01-11 Implement backend/frontend multi-stage images and the one-shot migration target/runner from section 5.7.
- [ ] M01-12 Expand Compose to db, migrate, api and web with health-based startup, internal network, named volumes and required environment checks.
- [ ] M01-13 Implement the web proxy, SPA fallback and container-aware API/database configuration; keep only the local web port public by default.
- [ ] M01-14 Update scripts/README/CI so the full-stack Docker path is primary and host debugging is separate.
- [ ] M01-15 Pass every Docker acceptance check in section 5.7.7, including clean startup, repeat startup, persistence, migration failure and upgrade. Preserve evidence.

**Output:** Complete Dockerfiles/Compose/proxy configuration, working local stack, lockfiles, verified migration, test output and setup instructions.

**Gate:** Both documented Compose startup paths work without host .NET/Node/PostgreSQL or manual migrations. Readiness reports 200/connected/current only against the actual migrated database. Database failure produces an honest degraded state. Browser, backend and Docker lifecycle tests pass. No runtime restrictions remain unreported.

**Connects to:** M02 reuses the verified application, persistence and test infrastructure.

### M02 — Identity, organizations and permissions

**Goal:** Establish data ownership and access boundaries before storing business records.

**Prerequisites:** M01 passed; D-02 permission policy defined.

**Tasks**
- [ ] M02-01 Model tenants, memberships, roles/permissions, branches and warehouses.
- [ ] M02-02 Implement sign-in/out, invitations, password reset and membership selection.
- [ ] M02-03 Add secure cookie/CSRF behavior and authorization services.
- [ ] M02-04 Require authenticated tenant/branch context in all future business operations.
- [ ] M02-05 Build tenant settings and authorized user/branch management screens.
- [ ] M02-06 Seed two isolated synthetic tenants and role-specific users.
- [ ] M02-07 Test guessed IDs, wrong membership, branch denial, read-only role and expired tokens.
- [ ] M02-08 Add local mail capture to default Compose, persist authentication keys and document safe initial-owner bootstrap; validate invitation/reset flow without a paid email account.

**Gate:** A user cannot read/write another tenant's records by changing IDs or supplied tenant values. UI restrictions and direct API restrictions agree.

**Connects to:** M03 master data belongs to authorized tenants; every later module uses this boundary.

### M03 — Product, supplier and customer master data

**Goal:** Establish valid references for trading documents.

**Tasks**
- [ ] M03-01 Model tenant-scoped product SKU, category, unit, price, reorder level and active state.
- [ ] M03-02 Model suppliers/customers, contact/address data, payment terms and credit-limit fields.
- [ ] M03-03 Add validated create/edit/archive APIs with concurrency handling.
- [ ] M03-04 Build paginated/searchable/filterable screens and clear empty/error states.
- [ ] M03-05 Prevent duplicate tenant SKU and unsafe deletion of referenced records.
- [ ] M03-06 Test same SKU allowed across different tenants and rejected within one tenant.

**Gate:** Authorized users can maintain required records; invalid inputs, duplicate identifiers and cross-tenant references fail correctly.

**Connects to:** M04 inventory references products; M05 references suppliers; M06 references customers.

### M04 — Inventory ledger and opening stock

**Goal:** One trusted quantity/cost foundation for all stock-changing actions.

**Prerequisites:** M03; D-04 numeric/cost policy and opening-stock approval process.

**Tasks**
- [ ] M04-01 Create movement, balance and source-document structures with database constraints.
- [ ] M04-02 Implement transactional inventory posting service and idempotency storage.
- [ ] M04-03 Post approved opening stock with costs and identifiable import/document source.
- [ ] M04-04 Add read-only stock balances and ledger views.
- [ ] M04-05 Implement reconciliation queries between ledger and balance projection.
- [ ] M04-06 Test rollback on failure, duplicate requests, invalid quantity and tenant isolation.

**Gate:** Opening 100 units creates one valid movement and matching quantity/cost. Retrying does not add another 100. No arbitrary direct balance-edit endpoint exists.

**Connects to:** Receipts, deliveries, returns, transfers and adjustments call these shared operations.

### M05 — Purchase orders and goods receipts

**Goal:** Move purchased goods into stock with traceable cost.

**Tasks**
- [ ] M05-01 Implement purchase drafts, lines, supplier references, approval and eligible cancellation.
- [ ] M05-02 Build receipt drafts linked to purchase lines/warehouse.
- [ ] M05-03 Support partial/full receipt and ordered/received/remaining quantities.
- [ ] M05-04 Post receipt and stock/cost effects atomically through Inventory.
- [ ] M05-05 Add permission/state checks, duplicate protection and source-linked history.
- [ ] M05-06 Test 100 ordered, 60 received, then 40 received; enforce D-05 over-receipt policy.

**Gate:** Purchase order alone changes no stock; posted receipts reconcile to stock and source order quantities/costs.

**Connects to:** M06 sells the stock received through this workflow.

### M06 — Sales orders and reservations

**Goal:** Commit stock to orders safely under concurrent requests.

**Tasks**
- [ ] M06-01 Implement sales drafts, lines, customer references and server-calculated snapshots.
- [ ] M06-02 Implement approval and credit-check service interface.
- [ ] M06-03 Implement atomic reservation and explicit shortage/backorder behavior.
- [ ] M06-04 Implement cancellation/release of remaining eligible reservations.
- [ ] M06-05 Build order screens showing requested, reserved, delivered and remaining quantities.
- [ ] M06-06 Test simultaneous reservations and stale draft edits.

**Gate:** With 10 units available, 20 simultaneous one-unit requests reserve at most 10. Cancellation frees exactly the outstanding reservation. Financial credit integration remains explicitly pending until M09.

**Connects to:** M07 dispatch consumes these reservations.

### M07 — Picking and delivery

**Goal:** Record actual outbound goods without double deduction.

**Tasks**
- [ ] M07-01 Create partial/full delivery drafts against eligible order quantities.
- [ ] M07-02 Implement pick/dispatch permissions and quantity validation.
- [ ] M07-03 Atomically post dispatch, stock movement, reservation reduction and cost snapshot.
- [ ] M07-04 Track remaining delivery quantities and produce printable delivery notes.
- [ ] M07-05 Test retries, concurrency, invalid order state and partial delivery.

**Gate:** Receive 100, reserve 20, dispatch 12: on-hand 88, reserved 8, available 80. Retry changes nothing. Cross-tenant source references fail.

**Connects to:** M08 may invoice only these eligible delivered quantities.

### M08 — Invoices and dues

**Goal:** Create accurate customer obligations from deliveries.

**Prerequisites:** M07; D-03 rounding/tax and D-08 numbering/date policy.

**Tasks**
- [ ] M08-01 Model invoice lines linked to eligible delivered quantities.
- [ ] M08-02 Calculate/store financial snapshots, due date and unique document number.
- [ ] M08-03 Prevent duplicate or excess invoice quantities, including concurrent requests.
- [ ] M08-04 Lock posted invoices; build invoice lists, details, print and dues view.
- [ ] M08-05 Test historical stability after product-price/settings changes.

**Gate:** Delivered quantity cannot be invoiced twice; invoice totals reproduce from stored inputs. Posting an invoice does not change inventory.

**Connects to:** M09 allocations reduce these receivables.

### M09 — Collections, allocations and integrated credit control

**Goal:** Keep payments and outstanding balances consistent.

**Tasks**
- [ ] M09-01 Record payments with method/reference, customer, amount and posting identity.
- [ ] M09-02 Allocate across invoices; support partial payment and unallocated credit.
- [ ] M09-03 Implement safe unallocation/reversal with audit trail.
- [ ] M09-04 Prevent allocation above available funds or eligible invoice balance.
- [ ] M09-05 Integrate live receivables/commitments into M06 credit checks and override logging.
- [ ] M09-06 Build customer statements and payment history.
- [ ] M09-07 Test duplicate payment, concurrent allocation and exposure transitions without double counting.

**Gate:** A 10,000 BDT invoice with 4,000 allocated payment leaves 6,000. Retrying does not reduce it twice. Purchase-to-collection demonstration is now complete, subject to all preceding gates.

**Connects to:** M10 handles returns/credits that change these balances.

### M10 — Returns, credit notes and refunds

**Goal:** Correct physical and financial effects while preserving source history.

**Prerequisites:** M09; D-07 return/refund approval policy.

**Tasks**
- [ ] M10-01 Create return lines linked to original deliveries/invoices.
- [ ] M10-02 Validate remaining returnable quantity under concurrency.
- [ ] M10-03 Record inspection and restock/quarantine with original cost reference.
- [ ] M10-04 Create and apply credit notes; record refunds separately.
- [ ] M10-05 Prevent double credit use/refund and unauthorized corrections.
- [ ] M10-06 Test damaged returns, partial returns, repeated submissions and over-return rejection.

**Gate:** A 1,000 applied credit reduces 6,000 due to 5,000. Damaged goods do not increase available stock. Quantities/credits remain linked to the original sale.

**Connects to:** Establishes correction semantics reused in M11 operational exceptions.

### M11 — Warehouse transfers and stock counts

**Goal:** Move and reconcile stock without creating or losing unaccounted units.

**Tasks**
- [ ] M11-01 Implement transfer approval, source dispatch, transit and destination receipt.
- [ ] M11-02 Handle partial receipts/discrepancies according to D-09.
- [ ] M11-03 Implement count sessions with agreed movement cutoff/freeze policy.
- [ ] M11-04 Post approved, reason-coded adjustments through the shared ledger.
- [ ] M11-05 Protect active reservations during negative adjustments.
- [ ] M11-06 Reconcile source + transit + destination quantities and costs.

**Gate:** A transfer of 10 preserves total owned quantity absent a separately approved loss/damage event; it never adds 10 to both locations. Counts cannot silently overwrite balances.

**Connects to:** M12 reports read complete warehouse operations.

### M12 — Reporting, migration imports and durable jobs

**Goal:** Produce reliable management outputs and safe data exchange.

**Tasks**
- [ ] M12-01 Add stock ledger, on-hand/available, low-stock, sales and customer-statement reports.
- [ ] M12-02 Add current/1–30/31–60/61–90/90+ day aging with agreed as-of-date boundaries.
- [ ] M12-03 Implement CSV templates, preview, row errors, validation and explicit commit.
- [ ] M12-04 Add approved opening-dues import with traceable sources; reconcile totals with the owner.
- [ ] M12-05 Add private attachment metadata/storage for explicitly required documents.
- [ ] M12-06 Introduce durable jobs/outbox for large imports/exports and notifications; add retries/failure review.
- [ ] M12-07 Test duplicate import handling, tenant boundaries and report reconciliation.
- [ ] M12-08 Package the real worker and required local storage/init services into default Compose; verify startup, private storage persistence and retry behavior.

**Gate:** Reports reconcile to posted source transactions. Failed or repeated imports/jobs do not silently duplicate data. Users can identify and correct rejected rows.

**Connects to:** M13 onboarding uses the import and operational capabilities.

### M13 — Tenant onboarding and staging deployment

**Goal:** Provision a business repeatably in a monitored deployed environment.

**Prerequisites:** M12; hosting, email/storage and lifecycle decisions D-10/D-11.

**Tasks**
- [ ] M13-01 Build owner-guided setup for tenant, users, branches and opening-data review.
- [ ] M13-02 Implement manual subscription state, grace/suspension behavior and export access according to the approved policy.
- [ ] M13-03 Provision isolated staging services with HTTPS, private database and secret storage.
- [ ] M13-04 Configure email, storage, durable cookie keys and least-privilege service roles.
- [ ] M13-05 Build immutable deployment artifacts; run migrations as an explicit controlled job.
- [ ] M13-06 Add readiness/liveness, logs, alerts, backup configuration and operator runbook.
- [ ] M13-07 Run new-tenant onboarding without direct database editing.
- [ ] M13-08 Reuse tested application images in staging; separate production secrets/TLS/release migration behavior from automatic local startup.

**Gate:** A new synthetic business can be provisioned and complete trading flows in staging with protected data and visible failures.

**Connects to:** M14 evaluates the release on production-like infrastructure.

### M14 — Release verification and hardening

**Goal:** Produce evidence supporting deployment, including failure and recovery paths.

**Tasks**
- [ ] M14-01 Execute the complete acceptance suite and record build/revision/environment.
- [ ] M14-02 Review tenancy/permission coverage across reports, files and jobs.
- [ ] M14-03 Run concurrency and rollback tests for inventory and financial posting.
- [ ] M14-04 Load-test documented datasets/workloads; inspect query plans/indexes and heavy exports.
- [ ] M14-05 Review dependency/security findings and resolve release-blocking issues.
- [ ] M14-06 Rehearse migration, application rollback and isolated backup restore.
- [ ] M14-07 Obtain business UAT on documents, balances and actual workflows.
- [ ] M14-08 Record remaining limitations and owner acceptance; do not hide failures behind a global “passed” status.
- [ ] M14-09 Re-run full-stack Compose acceptance on the release source, including empty and existing volumes, migration failure, recovery and required later services.

**Gate:** Correctness/security/recovery checks pass with reproducible evidence, performance targets are measured, and no unresolved critical issue blocks launch.

**Connects to:** M15 can now execute a controlled pilot cutover.

### M15 — Pilot launch, training and handover

**Goal:** Make the first release usable and supportable by a real business.

**Tasks**
- [ ] M15-01 Select the pilot and record operator/support responsibilities.
- [ ] M15-02 Import reviewed master records, opening stock and opening dues; obtain sign-off.
- [ ] M15-03 Agree cutover/freeze timing and rollback triggers; avoid duplicate entry between old/new systems.
- [ ] M15-04 Train each user role using complete task scenarios.
- [ ] M15-05 Launch, monitor first transactions and reconcile stock/customer statements.
- [ ] M15-06 Collect feedback, fix launch defects and separate new feature requests.
- [ ] M15-07 Deliver user guide, runbook, source handoff, ER diagram, API docs and test evidence.
- [ ] M15-08 Prepare a separate synthetic-data demo/video for showcasing only if requested.

**Gate:** Pilot owner accepts the agreed workflows and opening balances; operator can restore, deploy and handle incidents. Record actual acceptance, not an inferred approval.

**Connects to:** Future scope begins from observed customer needs and an explicit next-release decision.

## 11. Acceptance scenarios

These use synthetic quantities/amounts as test inputs, not customer facts. Extend them with approved policy-specific cases.

| Test ID | Scenario | Required result |
|---|---|---|
| AT-01 | API runs but PostgreSQL cannot connect | Liveness can be 200; readiness is degraded/503, not fake success. |
| AT-02 | Database connects but migration is pending | Status indicates migration required; no ready claim. |
| AT-03 | User from tenant A requests tenant B product/document/file/report | Access denied or safely not found; no data leakage. |
| AT-04 | Same SKU created twice in one tenant; once in another | Duplicate in same tenant rejected; other tenant allowed. |
| AT-05 | Opening stock 100 posted, then same idempotency key retried | Exactly one posting; balance remains 100. |
| AT-06 | Purchase order 100, receipts 60 and 40 | Stock increases on receipt only; remaining order quantity becomes zero. |
| AT-07 | 20 simultaneous one-unit reservations against 10 available | At most 10 reserved; remaining requests fail/backorder explicitly. |
| AT-08 | Receive 100, reserve 20, dispatch 12 | On-hand 88, reserved 8, available 80. |
| AT-09 | Invoice already-invoiced delivery quantity again | Rejected; no duplicated receivable. |
| AT-10 | Change current product price after invoice posts | Historical invoice values remain unchanged. |
| AT-11 | Invoice 10,000; allocated payment 4,000; applied credit 1,000 | Outstanding 5,000; no stock effect from payment/credit alone. |
| AT-12 | Two requests allocate the same available payment funds | Total valid allocations never exceed available payment. |
| AT-13 | Return beyond eligible delivered quantity | Rejected even under concurrent requests. |
| AT-14 | Return damaged goods | Quarantine increases; sellable availability does not. |
| AT-15 | Transfer 10 source to destination, with 4 received first | 6 remain in transit; no double-counting; traceable partial receipt. |
| AT-16 | Count adjustment would leave sellable stock below reservations | Blocked or explicitly resolved by approved exception workflow. |
| AT-17 | Error injected between document posting and ledger update | Whole database operation rolls back; no partial balance change. |
| AT-18 | Repeat import/job after timeout | No duplicated committed records; retry outcome visible. |
| AT-19 | Stale draft update overwrites newer data | Concurrency conflict returned; newer changes preserved. |
| AT-20 | Restore backup into isolated environment | Application starts, schema is compatible and sampled balances reconcile; RPO/RTO measured. |
| AT-21 | Tenant suspended under approved lifecycle policy | Behavior matches policy, including any grace/export access; unrelated tenants unaffected. |
| AT-22 | Clean configured Docker host runs build then up | Entire implemented stack starts; schema initialized; browser/API/database work without host toolchains. |
| AT-23 | Clean configured Docker host runs up --build | Same complete result as AT-22. |
| AT-24 | One-shot migration fails | Nonzero migration result; dependent new application services do not start as healthy. |
| AT-25 | Repeat startup and recreate containers with existing volumes | Saved data persists; no duplicate initialization or reset. |
| AT-26 | New release includes migration against existing synthetic data | Reviewed migration runs safely; data preserved and API/schema agree. |
| AT-27 | Later mail/storage/worker capabilities are implemented | Default startup includes all required services; no undocumented manual launch step. |

Maintain separate evidence for unit tests, PostgreSQL integration tests, API contract tests, browser tests, performance tests and manual UAT. Do not substitute an in-memory database for PostgreSQL concurrency/integrity tests.

## 12. Deployment and operational handover

### 12.1 Decisions required before deployment

No hosting provider, domain, paid service, region, machine capacity, production credential, email provider or storage provider has been selected or purchased in the recorded work. Select them explicitly and document their actual supported capabilities. Do not infer that a local development Compose file is a production deployment specification.

Required capabilities: supported Linux hosting for the application, compatible PostgreSQL, HTTPS/domain routing, private database access, secret management, private file storage where used, transactional email, durable jobs, monitoring, backups and restore access.

### 12.2 Deployment topology

Browser → HTTPS endpoint/reverse proxy → React static files and `/api` backend. Backend and worker access private PostgreSQL and private object storage. The worker is a separate executable only once M12 implements it. The current starter has no deployable worker. Section 5.7 defines the required local full-stack Compose implementation; production reuses tested images but retains explicit release migration controls and deployment-specific configuration.

Only public web entry points should be exposed. Use least-privilege runtime database credentials and a separate migration role. Persist authentication keys independently of disposable app containers. Environment values are supplied by deployment secrets/configuration, not committed source files.

### 12.3 Release procedure

1. Identify the exact source revision/archive and approved configuration versions.
2. Restore locked dependencies, compile/typecheck and run automated checks.
3. Build immutable backend/frontend artifacts and pin deployed image versions/digests.
4. Deploy the same artifacts to staging; run migration and workflow tests there.
5. Review migration impact and backward compatibility; capture a pre-change backup with verified recovery access.
6. Run the production migration once as a controlled release step; do not race migrations from multiple app startups.
7. Deploy app/worker/static assets and verify health, authentication, tenant isolation and a permitted smoke workflow.
8. Monitor errors/latency/jobs and verify representative stock and financial totals.
9. Record release result, operator, time, artifact and any follow-up work.

No provider-specific deployment command is invented here. Add exact commands to the runbook once D-10 is resolved and the infrastructure exists.

### 12.4 Rollback and incident handling

- Record triggers for stopping a release: failed readiness, failed migration, broken authorization, inconsistent balances or critical error regression.
- Roll back application artifacts only when compatible with the database schema.
- A destructive migration may need a forward fix or restoration plan; do not assume reversing an EF migration safely restores lost business data.
- Restrict affected writes if integrity is in doubt; preserve logs/audit evidence and inform the responsible owner.
- Reconcile recovered transactions and external effects before resuming normal work.
- Document who declares an incident, who restores service and who communicates with the pilot business.

### 12.5 Backup, retention and monitoring

Configure backups and PITR according to the selected recovery objectives. Restrict and protect backup access; include required files and authentication keys in the recovery design. Rehearse restore in isolation and record timings, latest recoverable transaction and reconciliation results. The blueprint calls for monthly restore rehearsal; adopt an operational schedule with a named owner at launch.

Monitor process/database readiness, application errors, latency, database capacity, failed/late jobs, outbox backlog and storage failures. Decide alert recipients and thresholds from observed behavior. Log trace/request identifiers without leaking sensitive payloads.

### 12.6 Customer onboarding and exit

Provision tenant and roles → set branches/warehouses → review import preview/errors → approve master/opening data → train users → cut over → reconcile initial operations. Record data retention, deletion/export process, support hours and subscription suspension/grace rules before onboarding a paying customer. No fee amount or commercial promise is specified in this file.

## 13. Open decisions and change control

### 13.1 Decision register

Resolve only the decisions needed for the active milestone. Continue independent work where safe; never fill a business-policy gap with an undocumented guess.

| ID | Decision still requiring confirmation | Required before |
|---|---|---|
| D-01 | Pilot business/contact, validated product workflow and sample documents | Business acceptance and pilot launch. |
| D-02 | Permission grants, approval thresholds, self-approval/segregation policy | Relevant approvals in M02/M05 onward. |
| D-03 | Tax applicability, invoice requirements, discount order, monetary rounding and due-date rules | M08 financial posting; draft calculations earlier need an explicit policy. |
| D-04 | Quantity restrictions, opening valuation, receipt cost components, weighted-average precision and edge cases | M04/M05 valuation. |
| D-05 | Over-receipt tolerance, order closure and receipt correction policy | M05. |
| D-06 | Credit exposure/limit policy, commitments, overdue handling and override authority | Full M09 credit control; interface exists in M06. |
| D-07 | Return eligibility/approval, damaged-goods disposition, credit/refund rules | M10. |
| D-08 | Document numbering, backdating and closed-period policy | Relevant posting, especially M08. |
| D-09 | Transfer discrepancies and count freeze/cutoff/reconciliation policy | M11. |
| D-10 | Hosting/domain/region, database/storage/email providers and deployment topology details | M13. |
| D-11 | Manual subscription statuses, grace/suspension/export/retention behavior | M13 and customer onboarding. |
| D-12 | Final service/recovery targets, support responsibility, alert recipients and operational review | M14/M15. |
| D-13 | External Git remote/CI publication authorization and repository owner | Remote CI or any push. This standalone plan remains outside GitHub. |

### 13.2 Change procedure

For any change, record the request, reason, owner decision, affected requirements/milestones, schema/API impact, test changes and migration/rollback implications. Update this file's version and progress log. Preserve prior results with their source revisions; do not retroactively claim an old test verified changed code.

New business modules, providers or paid integrations are separate scope decisions. Routine implementation details within accepted scope may be chosen by the developer and documented; business policies and material scope changes must not be silently invented.

## 14. Working agreement and AI handoff

### 14.1 Per-task implementation loop

Acceptance example → migration/schema design → domain/application operation → API contract → React workflow → relevant automated tests → review → demonstration → recorded completion evidence.

Use small reviewable changes. Keep secrets local. Run checks appropriate to the change. Fix critical correctness/security defects before adding dependent features. Record optional UX/features in a backlog rather than continually expanding the current milestone.

### 14.2 Collaboration record template

```text
Task ID:
Milestone:
Owner:
Reviewer:
Prerequisites / decisions:
Acceptance example:
Files and schema touched:
API/UI effects:
Verification commands and results:
Source revision or archive:
Known limitations:
Status: pending | in progress | blocked | verified complete
Next action:
```

One developer owns integration for a milestone. Shared work must agree API/schema contracts before frontend/backend implementation diverges. Do not let multiple contributors independently change the same migration sequence without reconciliation. A reviewer must be able to reproduce the results using the recorded source and environment.

### 14.3 Handoff prompt for another developer or AI

> Read this complete project plan before editing the source. Preserve PaikariFlow's selected stack, scope, module boundaries and milestone sequence. Inspect the supplied source and report differences from this plan. Current recorded state is M01 source prepared but runtime acceptance pending. Do not claim tests, deployment, customer approval or integrations succeeded without evidence. Recheck historical environment blockers rather than assuming they still apply. Start with the first unfinished acceptance task, keep existing working code, and complete database/API/UI/tests together where relevant. Do not disable security controls, introduce paid services, publish to GitHub, upload this plan to a repository, or replace the technology stack without explicit instruction. Record open business decisions instead of inventing values. At handoff, list changes, exact checks/results, remaining blockers and the next task ID. Keep this standalone plan outside the code repository.

### 14.4 What the receiver needs

- This Markdown file.
- The actual current source archive or authorized checkout; the Library link alone may not grant access.
- An approved machine with the required SDK/toolchain/registries.
- No production secrets initially; local synthetic data is sufficient for M01.
- Any owner decisions made after this version, plus their recorded approvals.

### 14.5 Final handover inventory

At M15, hand over source/revision and dependency locks; schema/migration history; API docs; ER/module diagram; user instructions; deployment and rollback runbook; backup/restore evidence; monitoring/incident ownership; test/UAT evidence; validated import templates; release notes and known limitations. Credentials must be transferred through an approved secret channel, never in this document.

## 15. Progress log and completion record

### 15.1 Current state summary

- Planning and roadmap exist; customer validation remains pending.
- M01 code/configuration source exists; backend/test-project compilation verified.
- M01 frontend installation/build, test execution, real database connection and browser verification remain unverified.
- Version 1.1 adds mandatory full-stack Docker images, automatic local schema setup and Compose lifecycle verification; these additions are requirements, not completed implementation.
- No remote CI result, production deployment or customer acceptance exists in the recorded work.
- M02–M15 are planned work, not delivered features.
- Current environment for a future session may differ from the earlier Windows environment; inspect it before using paths/commands.

### 15.2 Changelog

| Version/date | Change | Evidence/status |
|---|---|---|
| 1.0 / 16 November 2026 | Consolidated existing blueprint, roadmap, recorded starter implementation and verification results into a standalone handoff. | Planning document; no new runtime verification or deployment performed by creating this file. |
| 1.1 / 16 November 2026 | Owner requested full-stack Docker Compose build/start. Added primary startup contract, service responsibilities, automatic local migrations, persistence, security, failure/upgrade checks and milestone/test updates. | Plan updated only; recorded source archive is unchanged and full-stack Docker implementation remains pending. |

### 15.3 Future completion log

Append one row when a task/milestone result changes. Blank fields below are intentionally unfilled, not implied assignments or commitments.

| Date | Task/milestone | Owner/reviewer | Source reference | Check/evidence | Result | Next action |
|---|---|---|---|---|---|---|
| — | — | — | — | — | — | — |

**Next actionable task:** Complete M01-06 dependency locking and M01-11 through M01-14 full-stack Docker implementation, then verify M01-07 through M01-10 and M01-15 together on an approved environment. Do not label Milestone 1 complete until its expanded Docker acceptance gate is demonstrably satisfied.
