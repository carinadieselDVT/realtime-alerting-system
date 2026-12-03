# Graduate Challenge: Realtime Alerting System

**Duration:** 1 week (~15–20 hrs) | **Stack:** .NET 8+ (ASP.NET Core), SignalR, EF Core + SQL Server, Angular (Signals + RxJS, no NgRx)
**Focus:** Domain-Driven Design and Clean Architecture

---

## 1. Goal

Build a system that ingests metric readings, evaluates them against alert rules, raises alerts, and pushes them live to an Angular dashboard without page refresh.

You are assessed on **architecture and design quality first**, features second.

## 2. Domain Scenario

A monitoring tool for servers/services. Sources (e.g. `api-gateway`, `payments-db`) emit metric readings (CPU %, memory %, latency ms). Rules define thresholds. When a reading breaches a rule, an alert is raised. Operators acknowledge and resolve alerts.

## 3. Functional Requirements

### 3.1 Backend (.NET)

| # | Requirement |
|---|---|
| B1 | Ingest a metric reading via `POST /api/readings` (source, metric type, value, timestamp). |
| B2 | Manage alert rules via REST (CRUD): metric type, operator (`>`, `<`), threshold, severity (Low/Medium/High/Critical), optional source filter. |
| B3 | On each reading, evaluate active rules. A breach raises an **Alert**. Do not raise a duplicate while an open alert exists for the same rule + source. |
| B4 | Alert lifecycle: `Open → Acknowledged → Resolved`. Invalid transitions must be rejected by the domain, not the controller. |
| B5 | `GET /api/alerts` with filtering (status, severity, source), sorting and paging. |
| B6 | Push events over a **SignalR hub**: `AlertRaised`, `AlertStatusChanged`. |
| B7 | Persist rules and alerts with **EF Core + SQL Server**. Provide migrations and a `docker-compose.yml` (or documented LocalDB setup). |
| B8 | A background **simulator** (`BackgroundService`, toggleable via config) generates random readings every 1–2s so the system can be demoed without external input. |

### 3.2 Frontend (Angular)

| # | Requirement |
|---|---|
| F1 | **Live alerts table**: new alerts appear without refresh; status changes update in place. Columns: severity, source, metric, value vs threshold, status, raised at. |
| F2 | Table supports server-side paging, sorting and filtering (status, severity, source). |
| F3 | Row actions: Acknowledge, Resolve (disabled when invalid for current status). |
| F4 | **Live components** (minimum two beyond the table): e.g. summary cards (open count by severity) and a recent-readings sparkline/chart. All update in realtime. |
| F5 | Connection status indicator (connected / reconnecting / disconnected) with automatic reconnect. |
| F6 | Visual cue (highlight/flash) on newly arrived or changed rows. |
| F7 | Rule management screen (list + create/edit/delete). |

## 4. Architecture Requirements (mandatory)

### 4.1 Clean Architecture: solution layout

```
src/
  Alerting.Domain           // no dependencies
  Alerting.Application      // depends on Domain only
  Alerting.Infrastructure   // EF Core, SignalR publisher, simulator
  Alerting.Api              // controllers/minimal APIs, SignalR hub, DI composition root
tests/
  Alerting.Domain.Tests
  Alerting.Application.Tests
  Alerting.Api.IntegrationTests
```

Rules:
- Dependencies point **inward only**. Domain references nothing. Application references Domain only.
- No EF Core, SignalR or ASP.NET types in Domain or Application.
- Infrastructure implements interfaces defined in Application (repositories, `IAlertNotifier`, `IClock`).
- Api is the only composition root.

### 4.2 DDD requirements

- **Aggregates:** `Alert` and `AlertRule` as aggregate roots. Justify aggregate boundaries in the ADR.
- **Value objects:** at minimum `Severity`, `Threshold`, `MetricReading` / `MetricValue`, `SourceId`. Immutable, validated on creation.
- **Rich domain model:** behaviour lives in entities (`alert.Acknowledge(user)`, `rule.Evaluate(reading)`). **No anemic models, no public setters.**
- **Domain events:** `AlertRaised`, `AlertAcknowledged`, `AlertResolved`. Raised in the domain, dispatched by Application/Infrastructure after persistence. The SignalR push is a **handler of these events**, not called inline from a controller.
- **Ubiquitous language:** names in code match the scenario terms above, consistently, in backend and frontend.
- **Domain services:** use one only where logic doesn't belong to a single aggregate (e.g. rule evaluation across the active rule set).
- **Repositories:** interface per aggregate root, defined in Application/Domain, implemented in Infrastructure.

### 4.3 Application layer

- Use-case oriented: commands/queries (CQRS-style split encouraged; MediatR optional, hand-rolled is fine).
- Input validation (FluentValidation or equivalent) at the Application boundary.
- DTOs/read models separate from domain entities. Never return entities from the API.
- Consistent error handling via a Result type or domain exceptions mapped to `ProblemDetails`.

### 4.4 Frontend structure

- Feature-based folders (`alerts/`, `rules/`, `shared/`, `core/`).
- Standalone components, **Signals for state**, RxJS for the SignalR stream and HTTP.
- A single `AlertsRealtimeService` wrapping the hub connection, exposing streams/signals. Components never touch the hub directly.
- Unsubscribe correctly (`takeUntilDestroyed`); `OnPush` change detection.
- Typed models mirroring API contracts; no `any`.

## 5. Non-Functional Requirements

- **Testing:** unit tests for domain logic (rule evaluation, lifecycle transitions, value object validation); unit tests for application handlers with fakes; at least 2 API integration tests (e.g. `WebApplicationFactory`). Frontend: tests for the realtime service and one component.
- **Concurrency:** handle concurrent acknowledge/resolve on the same alert (optimistic concurrency via `RowVersion`).
- **Config:** connection strings and simulator settings via `appsettings` / environment, no secrets committed.
- **Docs:** `README` with run instructions, plus one **ADR** (1 page) covering aggregate boundaries and one trade-off you made.
- **Git:** small, meaningful commits; feature branches or clear history.

## 6. Out of Scope

Authentication/authorization, multi-tenancy, email/SMS notifications, deployment, message brokers (Kafka/RabbitMQ).

## 7. Stretch Goals (optional, don't start until core is done)

- Rule cooldown / auto-resolve when readings return to normal.
- Alert history/audit trail per alert.
- SignalR groups so clients subscribe by source.
- Outbox pattern for domain event dispatch.
- CI pipeline (build + test) via GitHub Actions / Azure DevOps.

## 8. Deliverables

1. Git repository with backend, frontend, and `docker-compose.yml`.
2. README (setup, architecture overview, assumptions).
3. ADR (1 page).
4. Short demo (live or 5-min recording): simulator running, alert appears live, acknowledge from the UI.

## 9. Assessment Rubric (100 pts)

| Area | Pts | What we look for |
|---|---|---|
| Clean Architecture adherence | 20 | Correct dependency direction, no leakage of infrastructure into inner layers |
| DDD modelling | 25 | Rich aggregates, value objects, domain events, ubiquitous language, invariants enforced in the domain |
| Realtime functionality | 15 | Live table and components update reliably; reconnect handled |
| Angular quality | 15 | Signals/RxJS usage, structure, OnPush, cleanup, typing |
| Testing | 10 | Meaningful domain and handler tests; not just coverage padding |
| Code quality & API design | 5 | Naming, validation, error handling, DTO separation |
| Docs, ADR & demo | 5 | Clear reasoning, reproducible setup |
| Concurrency & robustness | 5 | Optimistic concurrency, duplicate-alert prevention |

**Red flags (deductions):** anemic domain with logic in services/controllers, EF entities used as domain models, controllers calling SignalR directly, polling instead of push, public setters on aggregates.

## 10. Suggested Timeline

| Days | Focus |
|---|---|
| 1 | Solution skeleton, domain model + unit tests, ADR draft |
| 2 | Application use cases, EF Core persistence, migrations |
| 3 | API, SignalR hub, domain event → hub publishing, simulator |
| 4 | Angular scaffold, realtime service, alerts table |
| 5 | Live summary components, filters/paging, rule management |
| 6 | Integration/frontend tests, concurrency handling, polish |
| 7 | README, ADR final, demo |
