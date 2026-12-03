# Realtime Alerting System

Starter structure for the realtime alerting challenge. It contains the .NET Clean
Architecture solution, an Angular frontend, test projects, and a working
frontend-to-backend health check. Alerting features are intentionally left for
you to implement.

## Run locally

In one terminal, start the API:

```sh
dotnet run --project src/Alerting.Api
```

In another terminal, install frontend dependencies once and start Angular:

```sh
cd frontend
npm install
npm start
```

Open the URL printed by Angular (usually `http://localhost:4200`). The page
checks `/api/health` through the Angular development proxy and reports whether
the API is reachable.

Run backend tests from the repository root with `dotnet test`. Run frontend
tests from `frontend` with `npm test`.

## Structure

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

The project references point inward: Application depends on Domain,
Infrastructure depends on Application and Domain, and Api composes the outer
layers. Test projects are separated by layer. Add EF Core, SignalR, SQL Server,
and simulator functionality as you implement the challenge requirements.

run all tests
`dotnet test`
