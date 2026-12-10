# Realtime Alerting System

A .NET Clean Architecture backend and Angular frontend for evaluating metric
readings against alert rules, persisting alerts in SQL Server, and publishing
alert events over SignalR.

## Run locally

### Start SQL Server

Docker Compose starts SQL Server 2022 with a persistent named volume. Set a
local SA password in your shell; do not commit it to the repository. For the
connection-string example below, use a password that does not contain a
semicolon.

```sh
export MSSQL_SA_PASSWORD='Choose-a-strong-local-password1!'
docker compose up -d sqlserver
docker compose ps
```

Wait until `sqlserver` reports healthy. Configure the API and EF tools to use
the container:

```sh
export ConnectionStrings__AlertingDatabase="Server=localhost,1433;Database=RealtimeAlerting;User Id=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;TrustServerCertificate=True"
```

### Apply migrations and start the API

Run these commands from the repository root, in the same shell where the
connection string is set:

```sh
dotnet ef database update \
  --project src/Alerting.Infrastructure \
  --startup-project src/Alerting.Api \
  --context AlertingDbContext

dotnet run --project src/Alerting.Api
```

The API health endpoint is `http://localhost:5093/api/health` (or use the
address printed by ASP.NET Core). The SignalR hub is available at
`/hubs/alerts`.

The metric simulator is disabled by default. Enable it by exporting
`MetricReadingSimulator__Enabled=true` before starting the API. It generates
CPU, memory, and latency readings every 1–2 seconds for sources configured in
`src/Alerting.Api/appsettings.json`.

### Start the frontend

In another terminal:

```sh
cd frontend
npm install
npm start
```

Open the URL printed by Angular (usually `http://localhost:4200`).

## Tests

Run backend tests from the repository root:

```sh
dotnet test
```

Run frontend tests from `frontend`:

```sh
npm test
```

## Architecture

```text
src/
  Alerting.Domain/
  Alerting.Application/
  Alerting.Infrastructure/
  Alerting.Api/
tests/
  Alerting.Domain.Tests/
  Alerting.Application.Tests/
  Alerting.Api.IntegrationTests/
frontend/src/app/
  alerts/
  rules/
  shared/
  core/
```

Dependencies point inward: Application depends on Domain, Infrastructure
implements Application abstractions, and Api composes the layers. Infrastructure
contains EF Core persistence, SQL Server migrations, and domain-event-to-SignalR
notifications. The API maps the hub and exposes the HTTP endpoints.

## Stop local services

Stop the SQL Server container while keeping its data:

```sh
docker compose down
```

To also remove the local database volume and its data:

```sh
docker compose down --volumes
```
