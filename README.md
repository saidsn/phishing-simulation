# Phishing Simulation & Awareness Tool

A small full-stack application that sends **simulated** phishing emails to a target
address and tracks whether the recipient clicks the link inside them. An
authenticated administrator triggers attempts from a dashboard and watches their
status change from *sent* to *clicked* in real time.

> This is a training/awareness exercise. It only sends email to a local mail
> catcher and never delivers to real inboxes.

---

## Architecture

Two backend services with clearly divided responsibilities that communicate over
HTTP, plus a React frontend and MongoDB.

```
                 ┌───────────────┐
                 │   React SPA   │   (frontend, :8080 / :5173)
                 └───────┬───────┘
                         │  REST + JWT
                         ▼
                 ┌───────────────────────┐        ┌─────────────┐
                 │  NestJS management     │◄──────►│   MongoDB   │
                 │  service (:3000)       │  data  │  users,     │
                 │  - auth (JWT/bcrypt)   │        │  attempts   │
                 │  - owns the database   │        └─────────────┘
                 │  - lists attempts      │
                 └───┬───────────────▲────┘
        send request │               │  click callback
(POST /api/simulation)│              │ (POST /api/internal/attempts/clicked)
                     ▼               │
                 ┌───────────────────┴────┐        ┌─────────────┐
                 │  .NET simulation       │───────►│   Mailpit   │
                 │  service (:5080)       │  SMTP  │  (mail       │
                 │  - builds + sends mail │        │   catcher)  │
                 │  - /api/track/{id}     │        └─────────────┘
                 └────────────────────────┘
```

**Responsibilities**

| Service | Responsibility |
| --- | --- |
| **.NET simulation service** | Builds and sends the phishing email containing the unique tracking link, hosts the `GET /api/track/{id}` endpoint the link resolves to, and reports the click back to the management service. Stateless — it holds no database. |
| **NestJS management service** | Registration/login with token auth, owns MongoDB, records attempts, exposes the attempts list to the frontend, and calls the .NET service to actually send. It does **not** send email itself. |
| **React frontend** | Login/registration, a form to start an attempt, and a table of all attempts that reflects status changes. Talks only to the NestJS service. |

**Flow of a single attempt**

1. Admin submits a target email in the dashboard → `POST /api/attempts` on NestJS.
2. NestJS saves the attempt (`status: created`, unique `trackingId`), then calls
   the .NET service `POST /api/simulation/send`.
3. .NET builds the email with link `…/api/track/{trackingId}`, sends it via SMTP, and
   returns success. NestJS marks the attempt `sent` (or `failed` on error).
4. The target opens the link → `GET /api/track/{trackingId}` on .NET.
5. .NET calls back `POST /api/internal/attempts/clicked` (secured by a shared token).
   NestJS marks the attempt `clicked`.
6. NestJS pushes the change over Server-Sent Events; the dashboard updates the
   row live without a reload.

This keeps a single source of truth (NestJS owns the data) and demonstrates
service-to-service communication in **both** directions.

**Simulation service internals (Clean Architecture)**

The .NET service is organized into four projects with dependencies pointing
inward, so the domain and use cases have no knowledge of the web, SMTP, or HTTP:

```
simulation-service/
  SimulationService.sln
  src/
    SimulationService.Domain/          # entities/value objects, no dependencies
    SimulationService.Application/     # use cases + ports (interfaces); refs Domain
    SimulationService.Infrastructure/  # SMTP + HTTP adapters; refs Application
    SimulationService.Api/             # controllers + composition root; refs App + Infra
```

- **Domain** — `PhishingEmail`, `TrackingLink`, and `PhishingEmailFactory` (the lure
  content and the `/api/track/{id}` URL rule). Pure C#, no framework references.
- **Application** — the `SendPhishingEmail` and `RecordClick` use cases and the
  outbound ports `IEmailSender` / `IManagementNotifier`. Depends only on Domain.
- **Infrastructure** — `SmtpEmailSender` (MailKit) and `ManagementApiClient` (typed
  `HttpClient`) implement the ports. Concrete frameworks live only here.
- **Api** — thin controllers that map HTTP to use cases, plus `Program.cs`, which is
  the only place that wires the layers together (`AddApplication` + `AddInfrastructure`).

Dependencies only ever point toward the center, so business logic is testable in
isolation and the delivery mechanism (SMTP, HTTP, the web host) can change without
touching the domain.

---

## Tech stack

- **Simulation backend:** C# / .NET 8 (ASP.NET Core Web API), MailKit for SMTP
- **Management backend:** Node.js / NestJS, Mongoose, JWT + bcrypt
- **Frontend:** React 18 + Vite + TypeScript, React Router, Axios
- **Database:** MongoDB
- **Mail catcher:** Mailpit
- **Containerization:** Docker / Docker Compose

---

## Running it

### Option A — Docker Compose (recommended, one command)

Requires Docker Desktop.

```bash
docker compose up --build
```

This starts MongoDB, Mailpit, both backends, and the frontend. Then open:

| What | URL |
| --- | --- |
| **Dashboard** | http://localhost:8080 |
| **Mailpit inbox** (view simulated emails) | http://localhost:8025 |
| Management API | http://localhost:3000 |
| Simulation API (Swagger in dev) | http://localhost:5080/swagger |

Secrets fall back to development defaults so it runs out of the box. To override,
copy `.env.example` to `.env` and set `JWT_SECRET` / `INTERNAL_TOKEN`.

### Option B — Run each service locally (no Docker)

You need MongoDB and an SMTP catcher running. The quickest way to get those two is
still Docker:

```bash
docker run -d -p 27017:27017 --name phishsim-mongo mongo:7
docker run -d -p 1025:1025 -p 8025:8025 --name phishsim-mailpit axllent/mailpit
```

**1. Simulation service (.NET)** — http://localhost:5080

```bash
cd simulation-service
dotnet run --project src/SimulationService.Api
```

Configuration lives in `src/SimulationService.Api/appsettings.Development.json`; it
already points at `localhost:1025` (Mailpit) and uses a dev internal token.

**2. Management service (NestJS)** — http://localhost:3000

```bash
cd management-service
cp .env.example .env      # then set a JWT_SECRET
npm install
npm run start:dev
```

**3. Frontend (React)** — http://localhost:5173

```bash
cd frontend
cp .env.example .env      # VITE_API_BASE_URL defaults to http://localhost:3000/api
npm install
npm run dev
```

> The dev frontend runs on `:5173`. The management service's default
> `CORS_ORIGIN` is `http://localhost:5173`, so this works as-is.

---

## Reproducing the full send-to-click cycle

1. Open the dashboard (`:8080` for Docker, `:5173` for local dev).
2. Click **Register** and create an administrator account (password ≥ 8 chars).
   You are logged in automatically.
3. In **Start a new attempt**, enter any target address (e.g.
   `victim@example.com`) and click **Send phishing email**. A new row appears with
   status **sent**.
4. Open the **Mailpit inbox** at http://localhost:8025. You will see the simulated
   phishing email. Open it and click **Verify my account** (or copy the tracking
   link into a browser tab).
5. You are shown an awareness page confirming it was a simulation.
6. Back on the dashboard, the attempt's status flips to **clicked** the moment the
   link is opened, pushed live over Server-Sent Events (no reload needed).

---

## API summary

Interactive API docs (Swagger) are available when the stack is running:

- Management service (NestJS): http://localhost:3000/docs
- Simulation service (.NET): http://localhost:5080/swagger

**Management service (NestJS)**

| Method & path | Auth | Purpose |
| --- | --- | --- |
| `POST /api/auth/register` | – | Create an admin, returns a JWT |
| `POST /api/auth/login` | – | Log in, returns a JWT |
| `POST /api/attempts` | JWT | Start an attempt (`{ targetEmail }`) |
| `GET /api/attempts` | JWT | List all attempts |
| `GET /api/attempts/stream` | JWT | Server-Sent Events stream of attempt changes |
| `POST /api/internal/attempts/clicked` | Internal token | Click callback (called by .NET) |
| `GET /api/health` | – | Health check |

**Simulation service (.NET)**

| Method & path | Purpose |
| --- | --- |
| `POST /api/simulation/send` | Build + send the email (`{ trackingId, targetEmail }`) |
| `GET /api/track/{trackingId}` | Tracking link target; records the click |
| `GET /api/health` | Health check |

---

## Data model (MongoDB)

**users**

| Field | Notes |
| --- | --- |
| `email` | unique, lowercased |
| `passwordHash` | bcrypt hash (never plaintext) |

**attempts**

| Field | Notes |
| --- | --- |
| `targetEmail` | recipient |
| `trackingId` | unique, opaque (UUID), embedded in the link |
| `status` | `created` → `sent` → `clicked`, or `failed` |
| `createdBy` | id of the admin who triggered it |
| `sentAt`, `clickedAt`, `error` | populated as the lifecycle advances |

---

## Configuration

No secrets are hard-coded. Each service reads its configuration from environment
variables (or, for the .NET service, `appsettings*.json`). See:

- `simulation-service/src/SimulationService.Api/appsettings.json` (+ `.Development.json`)
- `management-service/.env.example`
- `frontend/.env.example`
- root `.env.example` (used by Docker Compose)

The `INTERNAL_TOKEN` must match between the two backends — it authenticates the
click callback.

---

## Tests

Unit tests cover the business logic of each service. Run them per service:

```bash
# .NET simulation service (xUnit + Moq) — domain, use cases, Refit client, controller
cd simulation-service && dotnet test

# NestJS management service (Jest) — auth, users, attempts, guard, SSE, client
cd management-service && npm test

# React frontend (Vitest) — API client session/error handling, auth context
cd frontend && npm test
```

---

## Security basics covered

- Passwords hashed with bcrypt (cost 12); the plaintext is never stored.
- JWT-protected endpoints; the attempts list requires a valid token.
- Server-side validation on every DTO (class-validator) with unknown fields
  rejected.
- The public tracking id is a random UUID, so it does not leak database ids.
- Internal service-to-service endpoint is gated by a shared secret and is never
  exposed to the frontend.
- Login returns the same error for unknown email and wrong password.

---

## Assumptions & trade-offs

- **NestJS owns the database; .NET is stateless.** Rather than having both
  services write to Mongo, the .NET service reports clicks back to NestJS over
  HTTP. This gives a single source of truth and shows two-way service
  communication, at the cost of one extra internal call per click.
- **Any registered admin sees all attempts.** The tool is treated as a shared
  team dashboard, so `GET /api/attempts` returns every attempt rather than filtering
  by creator. `createdBy` is stored so per-user scoping is a small change later.
- **Email delivery is mocked** with Mailpit; no real provider is used, per the
  task notes. Swapping in a real SMTP provider is only a config change.
- **The tracking pixel/redirect is a full HTML page**, not a 1×1 image, so the
  click is visible and doubles as an awareness message.
- **Send is synchronous.** `POST /api/attempts` waits for the .NET call to finish so
  the returned status is accurate. For higher throughput this would move to a
  queue/background job.
- **Known advisory:** MailKit surfaces NuGet advisory `NU1902` (moderate) on
  current versions. It is a build-time warning, not an error, and does not affect
  this local simulation; in a production build I would track the upstream fix.

## What I'd do next with more time

- End-to-end / integration tests across the services (unit tests are already in
  place — see [Tests](#tests)).
- Refresh tokens and rate limiting on the auth endpoints.
- Retry/backoff on the service-to-service calls and a `bounced` status.
- Per-attempt open vs. click distinction and basic reporting/metrics.
```
