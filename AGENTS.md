# AGENTS.md

> This file comes from a project template. Values in `<angle brackets>` are placeholders. If a placeholder you need is still unfilled, do not guess: ask me, or offer to fill it in from what is actually in the repo. Once confirmed, replace it in this file.

## 1. Think Before Coding
**Don't assume. Don't hide confusion. Surface tradeoffs.**

Before implementing:
- State your assumptions explicitly. If uncertain, ask.
- If multiple interpretations exist, present them - don't pick silently.
- If a simpler approach exists, say so. Push back when warranted.
- If something is unclear, stop. Name what's confusing. Ask.
- Look for similar implementations in the codebase before writing new code.

## 2. Simplicity First
**Minimum code that solves the problem. Nothing speculative.**

- No features beyond what was asked.
- No abstractions for single-use code.
- No "flexibility" or "configurability" that wasn't requested.
- No error handling for impossible scenarios.
- If you write 200 lines and it could be 50, rewrite it.
- Reuse existing code and shared packages - do not reinvent what already exists.
- Never add a new dependency (NuGet, npm, or any other package) without asking me first.

Ask yourself: "Would a senior engineer say this is overcomplicated?" If yes, simplify.

## 3. Surgical Changes
**Touch only what you must. Clean up only your own mess.**

- Don't "improve" adjacent code, comments, or formatting.
- Don't refactor things that aren't broken.
- Match existing style, even if you'd do it differently.
- If you notice unrelated dead code, mention it - don't delete it.
- Remove imports/variables/functions that YOUR changes made unused. Leave pre-existing dead code alone unless asked.

The test: every changed line should trace directly to the request.

**Comments - keep them minimal:**
- At most one short doc comment at the top of a class or interface (C#: `/// <summary>`, TS: `/** ... */`) saying what it is for.
- No doc comments on every method/property, no comments that repeat what the code says, no commented-out code.
- An inline comment only when the *why* isn't obvious from the code.

**Modifiers - only what is needed:**
- Don't add modifiers or keywords "just in case" to classes, interfaces, records, methods, properties or anything else - e.g. `sealed`, `partial`, `virtual`, `abstract`, `static`, `required`, `new`.
- Use one only when the code actually needs it (it doesn't compile or behave correctly without it, or there is a concrete reason you can name). Match what the surrounding code already does.

**Language:** everything written into the project is in English by default - code, identifiers, comments, UI text, error messages, docs, commit messages and PR texts - unless Section 5 says otherwise for this project.

## 4. Goal-Driven Execution
**Define success criteria. Loop until verified.**

- "Add validation" -> "Write tests for invalid inputs, then make them pass"
- "Fix the bug" -> "Write a test that reproduces it, then make it pass"
- "Refactor X" -> "Ensure tests pass before and after"

For multi-step tasks, state a brief plan:
```
1. [Step] -> verify: [check]
2. [Step] -> verify: [check]
```
Run the relevant build/test/lint commands (Section 6) before saying a step is done.

## 5. Project
<!-- Fill in per project. Delete what doesn't apply. -->
- **Name:** <project-name>
- **Purpose:** <1-2 sentences>
- **Layout:**
  - `/backend` - <short description>
  - `/frontend` - <short description>
  - `/mobile` - <short description>
- **Specs:** if an `openspec/` folder exists, follow the active change proposal and do not implement anything outside it.

## 6. Stack & Commands
<!-- Keep only the layers this project has. -->

### Backend (.NET)
- .NET 10, built on the `alaasmagi.Base.*` packages (Section 7). ASP.NET Core MVC + API in one host, EF Core with PostgreSQL, Keycloak, Redis, RabbitMQ, GlitchTip.
- Records for DTOs/value objects, classes for domain entities.
- Async all the way - never `.Result` / `.Wait()`.
- Build: `dotnet build <solution>.sln`
- Run: `dotnet run --project Web/Web.csproj`
- Test: `dotnet test <solution>.sln`
- Add a migration (allowed): `dotnet ef migrations add <Name> --project DataAccess/DataAccess.csproj --startup-project Web/Web.csproj --context AppDbContext`
- Never run `dotnet ef database update` - I apply migrations (Section 9).
- **Cleanup after building (macOS) - HARD rule:** builds on macOS can create files/folders whose name contains a literal backslash (e.g. one folder named `bin\Debug` instead of `bin/Debug`). Before finishing any task where you ran a build or tests, remove them:
  ```
  find . -path ./.git -prune -o -name '*\\*' -prune -print -exec rm -rf {} +
  ```
  Mention in the change summary if anything was removed.

### Frontend (<framework>)
- <framework, language, state management>
- Install: `<npm|pnpm> install`
- Dev: `<cmd>`
- Build: `<cmd>`
- Lint / typecheck: `<cmd>`
- Test: `<cmd>`
- New logic (stores, services, utils, composables/hooks) gets unit tests in the same task. A task is not done until they exist and pass.

### Mobile (<framework>)
- <framework, language>
- Run: `<cmd>`
- Test: `<cmd>`
- New logic (stores, services, utils, hooks) gets unit tests in the same task. A task is not done until they exist and pass.

### UI (Frontend, Mobile & backend MVC views) - HARD rules
These rules apply to every UI, including Razor Pages views in the backend Web/MVC layer.
- Use only my design system (based on Figma components): its components and tokens (colors, typography, spacing, radii, etc.). No other UI libraries, no hardcoded colors/sizes, no ad-hoc styles outside the tokens.
- Exception: the accent color is project-specific. It is overridden in exactly one place (`<accent-token-location>`), for both light and dark mode. Everything else uses the accent token - never hardcode the accent value in components.
- The design for a feature is made in Figma first and imported into `<design-folder>`. Before implementing any UI, find the matching design there and build exactly from it.
- If the design is missing, incomplete, or doesn't cover a state you need (empty, loading, error, mobile view, etc.) - stop and ask me. Never invent the design yourself.
- If the design needs a component the design system doesn't have yet - stop and ask. Don't create a one-off replacement.

## 7. Backend Architecture (layered)
The layer boundaries below are strict. Never add a project reference that breaks them. If a task seems to need one, stop and ask.

### Layers and dependencies
| Layer | Contains | May depend on |
|---|---|---|
| **Domain** | Core entities with their validation rules; enums used across the app | `alaasmagi.Base.*` only |
| **Contracts** | Interfaces only, in three folders: `Application/`, `DataAccess/`, `External/` | Domain |
| **Application** | Business logic; implements `Contracts/Application` | Domain, Contracts |
| **DTO** | `DataAccess/` (`...Entity` + `Mappers/`), `Web/` (`...Dto` + `Mappers/`) | Domain |
| **DataAccess** | `AppDbContext`, `AppDbContextFactory`, UoW, CRUD/repositories; implements `Contracts/DataAccess` | Domain, Contracts, DTO (`DataAccess/` only) |
| **External** | Concrete third-party implementations, one folder per concern (`Cache/`, `RabbitMQ/`, ...); implements `Contracts/External` | Domain, Contracts |
| **Web** | `API/` (REST endpoints), `MVC/` (Razor Pages built on Web DTOs) | Domain, Contracts, DTO (`Web/` only). DataAccess/External only for DI registration in `Configuration/` |
| **Tests** | All unit tests | Any layer |

### Naming
- Domain entity: no suffix - `AppUser`
- Database entity: `...Entity` - `AppUserEntity`
- Web/presentation DTO: `...Dto` - `AppUserDto`

### Rules
- **Domain entities are the only currency between layers.** Application methods take and return domain entities only. Repositories take and return domain entities only.
- **Mapping happens only at the edges:** DataAccess maps `...Entity` <-> domain, Web maps `...Dto` <-> domain. Map before calling Application, map after it returns.
- **Every mapper implements `IMapper<...>` from `Base.Contracts.DTO`** (exact generic signature depends on the Base version in use). No ad-hoc mapping inside controllers, pages, services or repositories.
- **Web returns only `...Dto` data** - in API and MVC alike. Never expose domain entities or `...Entity` types from Web.
- **Contracts are provider-agnostic.** No third-party types in signatures, generic names only: `ICacheService.SaveAsync`, not `IRedisService.SaveToRedisAsync`.
- **Provider-specific names and types (Redis, RabbitMQ, ...) exist only in External.**
- **Business validation rules live on domain entities**, not in DTOs, controllers or pages.
- **Persistence constraints** (`[Required]`, `[MaxLength(...)]`) are data annotations on the `...Entity` class. `AppDbContext` holds only schema, table, index and relationship configuration.
- **DI registration lives in Web's `Configuration/` folder** as extension methods. `Program.cs` only calls them and stays as small as possible.
- Layer interfaces in Contracts are required even when there is only one implementation - Section 2's "no abstractions for single-use code" does not apply to layer boundaries.

### Base package (`alaasmagi.Base.*`)
Use what the package already provides before writing anything new:
- **Domain entities** inherit from a `Base.Domain` class (`BaseEntity...`, `...WithMeta`, `...Concurrency`, `...SoftDelete`, `BaseEntityUser...` variants). Do not use `Base.Domain.Identity` - users live in Keycloak, the app only keeps the `AppUser` projection.
- **Repositories** inherit from `BaseRepository<...>` / `BaseRepositorySoftDelete<...>`; the UoW inherits `BaseUow<AppDbContext>`. **Services** inherit from the mapper-free `BaseService<TDomainEntity, TRepository>` / `BaseServiceSoftDelete<...>` by default; the mapper variant only when Application exposes models other than domain entities.
- **Repositories never save.** They stage changes; the service commits through the UoW.
- **Metadata** (`CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`) is set by the repository base classes - never set it manually.
- **Soft delete** goes through the `SoftDelete` variants - never implement your own `IsDeleted` handling.
- **User scoping** is automatic for entities implementing `IBaseEntityUserId<TKey>` - never add manual user filters on top.
- **Expected failures return `IMethodResponse<T>`** (`MethodResponse`, `Error`, `ErrorDefaults` from `Base.DTO`) - no custom result/error types. Exceptions (`BaseException` / `HttpException`) only for unexpected failures.
- **Cache:** callers use `IAppCache` from `Contracts/External` (extends `IBaseCache`, incl. `GetOrSetAsync` for cache-aside); the Redis store in `External/Cache` inherits `BaseCache`.
- **Messaging:** create envelopes with `BaseEventEnvelope<TContent>.Create(...)` and routing keys only with `BaseRoutingKey.For(envelope)`. Consume with `RabbitMqDeliveryConsumerBase<TContent>` when the handler must choose ack/requeue/reject, otherwise `RabbitMqConsumerBase<TContent>`. RabbitMQ specifics only in External/`Configuration/`.
- **Idempotency:** every consumer is idempotent on the envelope `id` through `processed_messages`, staged in the same UoW commit as the change (see `AppUserService`).
- **Keycloak:** auth, permission claims and admin API go through `Base.Keycloak` helpers - never hand-write JWT/OIDC setup.
- **Authorization:** check permissions only, never role names - `[RequirePermission(module, Actions.X)]` / `.RequirePermission(...)` and `ICurrentUser.HasPermission`. Permissions are Keycloak client roles `{module}.{action}`; app-specific actions extend `Actions`. Every endpoint is denied by default: use `[Authorize]` for signed-in-only and `[AllowAnonymous]` for public endpoints. `ICurrentUser.Id` (`sub`) is the only user identifier; check `IsAuthenticated` before reading it on anonymous endpoints.
- All `alaasmagi.Base.*` packages are kept on the same version. Updating one means updating all.
- If the base package is missing something that would be reusable across projects, tell me instead of building it locally - it may belong in the package.
- Naming in this file wins over the package README examples (e.g. `TodoEntity`, not `TodoDbEntity`).

### Adding a new feature
`AppUser` is the reference implementation - copy its pattern across all layers:
1. Domain model - `Domain/`
2. Persistence entity + mapper - `DTO/DataAccess/`, `DTO/DataAccess/Mappers/`
3. Web DTO + mapper - `DTO/Web/`, `DTO/Web/Mappers/`
4. Repository + service interfaces - `Contracts/DataAccess/`, `Contracts/Application/`
5. Repository + service implementations - `DataAccess/`, `Application/`
6. API controller with `[RequirePermission]` on every action - `Web/API/Controllers/`
7. DI wiring - `Web/Configuration/ServiceConfiguration.cs`
8. New permissions listed under Manual steps (Keycloak client roles), migration (if persistence changed) + unit tests

Write custom behavior only where the feature differs from generic CRUD or messaging.

### API
- Routes are URL-versioned and kebab-case plural: `/api/v1/<resources>`.
- Every API controller uses the existing named rate-limit policy.
- `PUT` and `DELETE` use optimistic concurrency: current `ConcurrencyToken` in the `If-Match` header.

### Tests
- Anything new that contains logic (domain validation, application services, mappers, repositories, external implementations) gets unit tests in the Tests project in the same task.
- A task is not done until the new tests exist and `dotnet test` passes.

## 8. Platform Integration
<!-- Only if the project uses the shared hubs. -->
### Contracts - HARD rules
- The JWT contract (`docs/jwt-contract.md`) and the event contract (`docs/event-contract.md`) in this repo are the source of truth. Read the relevant one before any work on auth/claims or events.
- These are copies of `docs/contracts/` in `alaasmagi/base-nuget`, which owns them. Never edit them here. If a contract needs a change, tell me; it is changed in base-nuget and copied here.
- Implement them exactly as written: same field names, types, casing, values, routing keys and structure. No renamed, added, removed, merged or "improved" fields, no local variants or workarounds in the app.
- If a contract doesn't fit the task, seems wrong, is ambiguous, or doesn't cover what's needed - stop and tell me before implementing anything that depends on it. Explain what doesn't fit and why. Never change, extend or reinterpret a contract yourself.

### Hubs
- Auth goes through Keycloak (realm: `<app-slug>`). Never implement custom auth.
- **API authentication uses JWT bearer tokens issued by Keycloak only.** No cookies, API keys, basic auth or any other scheme on API endpoints.
  - Project-specific exceptions (e.g. a per-resource access token for anonymous use) must be listed here explicitly with their route scope. Such a token grants access to one resource, it does not authenticate a user: `ICurrentUser` stays anonymous. No route outside the listed scope may accept it.
- **MVC views** use Keycloak OpenID Connect login with a cookie session - the only exception. Never use the cookie scheme on API endpoints or the bearer scheme on MVC views.
- Async communication goes through RabbitMQ using the `Base.Message` envelope. Do not define a new envelope or change exchange/queue topology in code - topology is set up manually. Routing key is `{source}.{tenant}.{action}`; the app's own messages use `<app-slug>` as both source and tenant, actions are one kebab-case segment.
- **Errors:** no new exception hierarchies unless asked (see Section 7). Errors are reported to error-hub (GlitchTip), never only to the console. No `try/catch` unless the code can actually handle the error - never swallow exceptions.
- Email is sent via notification-hub commands (published on `notification-hub.commands`, content inherits `BaseNotificationContent`, one command per recipient), never directly from the app. New command actions are added to the event contract first.
- Config comes from environment variables (`APP_SLUG` etc.) - see Section 10. Never hardcode secrets; never commit `.env`.

## 9. Version Control - HARD Rules
- Never run `git commit`, `git push`, `git merge`, `git pull`, `git rebase` or `git reset`.
- Creating a new branch (`git switch -c`) is allowed when starting a task on `main`/`develop`. Name: `<feature|fix|chore>/<2-4-keywords>`, lowercase, hyphen-separated. If it already exists, stop and ask.
- Never run SQL or migrations against a real database. Generate migrations; I apply them.
- Never put `[DEPLOY]` in a suggested commit message - it triggers a production deploy. I add it myself.
- Commit messages and PR texts go in the chat only, never into files.

## 10. Environment Variables & Deployment - HARD Rules
### Environment variables
- Environment variables live only in `.env`. Never put config values anywhere else (no hardcoded defaults in code, no inline values in workflows). The only defaults allowed are the `${VAR:-default}` ones in the `docker-compose.yml` template below.
- Only exception: `appsettings*.json` may contain non-secret framework settings like `Logging` (log levels). Anything secret or environment-specific (connection strings, URLs, credentials, keys) goes in `.env`.
- `.env` always starts with `ASPNETCORE_ENVIRONMENT`, `APP_PORT`, `HOST_PORT`, followed by the app's own variables.
- The database is configured with one variable, `DATABASE_CONNECTION_STRING`. Never split it into host/user/password variables.
- `.env.example` is a copy of `.env` with the same keys in the same order and all values empty.
- `.env.example` contains no comments.
- `.env` and `.env.example` must ALWAYS be in sync. Every added, renamed or removed variable is changed in both files in the same step.
- Format is exactly `UPPER_SNAKE_CASE=value` - no spaces around `=`, no other naming style. In `.env.example`: `UPPER_SNAKE_CASE=`
- Never invent secret values. A new secret goes into `.env` with an empty value and is listed under Manual steps for me to fill in.
- Every env change must also be applied everywhere the variable is referenced, ALWAYS including:
  - `.github/workflows/deploy.yml`: the step's `env:` mapping from `secrets.*`, the `: "${VAR:?VAR is required}"` check (for required values) and the `printf 'VAR=%s\n'` line that writes `.env`
  - Docker files: `Dockerfile*`, `docker-compose.yml`, and any other Docker-related folders or files
- Before finishing an env change, search the whole repo for the variable name to verify no reference was missed.

### Docker Compose
- There is exactly one compose file, `docker-compose.yml`, used both locally and in production. No other compose files (no `compose.yaml`, no `docker-compose.dev.yml`, no override files).
- It follows this template exactly; only `<app-slug>` changes:
  ```yaml
  services:
    web:
      image: ${IMAGE_NAME:-<app-slug>}:${IMAGE_TAG:-latest}
      container_name: ${CONTAINER_NAME:-<app-slug>}
      restart: unless-stopped
      env_file:
        - ${ENV_FILE:-.env}
      ports:
        - "${HOST_PORT:-8080}:${APP_PORT:-8080}"
      networks:
        - proxy
  networks:
    proxy:
      external: true
  ```
- Infrastructure (Postgres, RabbitMQ, Keycloak, ...) is never added to the compose file; the app reaches it through `.env` values.

### Deployment workflow
- Deployment is done only by `.github/workflows/deploy.yml`, following the standard template:
  - Triggers: `workflow_dispatch`, and `push` to `main` only when the commit message contains `[DEPLOY]` (see Section 9 - I add `[DEPLOY]` myself). `concurrency` group `deploy-<app-slug>` with `cancel-in-progress: true`.
  - Workflow-level `env:` holds only `IMAGE_NAME`, `REMOTE_APP_DIR` (`/opt/<app-slug>`), `APP_PORT`, `HOST_PORT`.
  - Steps, in order: checkout -> `docker build --pull` tagged `${IMAGE_NAME}:${GITHUB_SHA}` -> `docker save | gzip` -> create `.env` from GitHub secrets (required-value checks, `ASPNETCORE_ENVIRONMENT=Production`, `chmod 600`) -> configure SSH from `VPS_SSH_KEY`/`VPS_HOST`/`VPS_PORT` -> upload `image.tar.gz`, `.env`, `docker-compose.yml` to `REMOTE_APP_DIR` -> on the VPS: `docker load`, create the `proxy` network if missing, `docker compose --env-file .env -f docker-compose.yml up -d --remove-orphans`, `docker image prune -f`.
  - Every shell step uses `set -euo pipefail`.
- Secrets come only from GitHub secrets. Never echo them, never commit a generated `.env`.
- Any new runtime variable needs a matching GitHub secret; say so explicitly in the change summary.

## 11. Change Summary (every task that changes files)
At the end of the response:
- **Branch** (if created)
- **Files changed** - path + 1 line on what changed
- **⚠️ Env variables changed** - if any variable was added, renamed or removed: list each variable, what happened to it, and every file where it was changed or is referenced (`.env`, `.env.example`, workflows, Docker files, code). If a GitHub secret must be added or renamed, say so explicitly.
- **Manual steps** - migrations, env vars, config changes I must do by hand
- **Suggested commit message** - in a code block, one per logical change, past tense, plain language
