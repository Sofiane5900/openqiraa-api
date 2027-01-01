# OpenQiraa

The .NET backend of a reader that helps French speakers learn Modern Standard Arabic by reading real, freely licensed books.

You read actual texts at your level. Every word is marked by status — new, learning 1 to 4, known, or ignored — and each word you mark goes into your personal word bank. Flashcards are built from the sentences in which you actually met the word, not from isolated vocabulary lists, and spaced repetition schedules each review. V1 targets the full loop: read, mark, review, and track progress.

## Status

The foundation milestone is complete: the Lemma slice works end to end, from domain rules to HTTP endpoints, with tests at three levels. The library, the next milestone, has not started.

Already in place: layered architecture, Auth0 authentication with authorization policies, Serilog structured logging, global exception handling, and a background job that records a daily snapshot of each user's known-word count — the data behind the future progression chart.

## Stack

| Area | Choice |
| --- | --- |
| Language | .NET 10, C# |
| API | ASP.NET Core, controllers |
| Data | EF Core 10, SQL Server 2022 |
| Authentication | Auth0 — the API validates JWTs, authorization by policies |
| Logging | Serilog — structured logs, one line per request |
| Tests | xUnit, Shouldly, Moq, Testcontainers |
| Local environment | Docker Compose (SQL Server) |
| Package versions | Central Package Management (`Directory.Packages.props`) |

## Architecture

```
.
├── OpenQiraa.slnx
├── Directory.Build.props             # common properties (net10.0, nullable, C# latest)
├── Directory.Packages.props          # centralized package versions
├── docker-compose.yml                # local SQL Server
├── src/
│   ├── OpenQiraa.Domain/             # entities and business rules, no dependencies
│   ├── OpenQiraa.Application/        # use cases (handlers), depends on Domain
│   ├── OpenQiraa.Infrastructure/     # EF Core, migrations, background jobs
│   └── OpenQiraa.Api/                # controllers, auth, logging, composition
└── tests/
    ├── OpenQiraa.Domain.Tests/            # unit tests, Shouldly
    ├── OpenQiraa.Application.Tests/       # unit tests, Moq
    └── OpenQiraa.Api.IntegrationTests/    # HTTP integration, Testcontainers + WebApplicationFactory
```

Dependencies point inward: the Domain references no project and no package; Application only knows the database through `IAppDbContext`; the Api is the only layer aware of Auth0 and Serilog. Business rules live in the entities themselves — an invalid state is rejected at construction time.

## API

All routes require a valid Auth0 token. `PUT /definition` additionally requires the `write:definitions` permission.

| Method | Route | Purpose | Responses |
| --- | --- | --- | --- |
| GET | `/api/lemmas/{id}` | Lemma details (text, definition, root) | 200, 401, 404 |
| PUT | `/api/lemmas/{id}/definition` | Update the definition | 204, 400, 401, 404 |
| PUT | `/api/lemmas/{id}/status` | Change the word status for the current user | 204, 400, 401, 404 |

A 400 covers a route id that disagrees with the body, as well as invalid payloads. Domain errors (`DomainException`) are mapped to a 400 by a global exception handler; anything else returns a 500 with the context logged.

## Running locally

Prerequisites: the .NET 10 SDK and Docker.

```bash
# 1. Database
cp .env.example .env                  # set MSSQL_SA_PASSWORD
docker compose up -d

# 2. Secrets (connection string, never committed)
dotnet user-secrets set "ConnectionStrings:Database" \
  "Server=localhost,1433;Database=OpenQiraa;User Id=sa;Password=<MSSQL_SA_PASSWORD>;TrustServerCertificate=True" \
  --project src/OpenQiraa.Api

# 3. Migrations
dotnet ef database update \
  --project src/OpenQiraa.Infrastructure \
  --startup-project src/OpenQiraa.Api

# 4. API
dotnet run --project src/OpenQiraa.Api
```

The Auth0 configuration (domain, audience) is in `appsettings.json`. In development, OpenAPI and the Scalar UI are available.

## Tests

```bash
dotnet test
```

Three levels:

- **Domain**: unit tests with Shouldly — business rules and their boundaries.
- **Application**: unit tests with Moq — handlers with dependencies replaced.
- **API**: integration — the whole application boots in `WebApplicationFactory` with a disposable SQL Server (Testcontainers); each endpoint is tested for its happy path, 404, 400, and 401.

Docker must be running for the third level.
