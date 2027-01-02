# OpenQiraa

Backend .NET d'un lecteur pour apprendre l'arabe standard, en français, en lisant de vrais livres libres de droits.

Tu lis des textes à ton niveau. Chaque mot porte un statut : nouveau, en cours 1 à 4, connu, ignoré. Tout ce que tu marques rejoint ta banque de mots, et les flashcards sont créées à partir des phrases où tu as réellement rencontré le mot, puis révisées par répétition espacée. La V1 vise la boucle complète : lire, marquer, réviser, suivre sa progression.

## Stack

- .NET 10, ASP.NET Core
- EF Core, SQL Server
- Auth0
- Serilog
- xUnit, Shouldly, Moq, Testcontainers
- Docker

## Architecture

```
.
├── OpenQiraa.slnx
├── Directory.Build.props
├── Directory.Packages.props
├── docker-compose.yml
├── src/
│   ├── OpenQiraa.Domain/
│   ├── OpenQiraa.Application/
│   ├── OpenQiraa.Infrastructure/
│   └── OpenQiraa.Api/
└── tests/
    ├── OpenQiraa.Domain.Tests/
    ├── OpenQiraa.Application.Tests/
    └── OpenQiraa.Api.IntegrationTests/
```

## API

Toutes les routes exigent un jeton Auth0 valide ; `PUT /definition` exige en plus la permission `write:definitions`.

| Méthode | Route | Rôle | Réponses |
| --- | --- | --- | --- |
| GET | `/api/lemmas/{id}` | Détail d'un lemme | 200, 401, 404 |
| PUT | `/api/lemmas/{id}/definition` | Modifier la définition | 204, 400, 401, 404 |
| PUT | `/api/lemmas/{id}/status` | Changer le statut d'un mot | 204, 400, 401, 404 |

## Lancer en local

Prérequis : SDK .NET 10 et Docker.

```bash
# 1. Base de données
cp .env.example .env                  # définir MSSQL_SA_PASSWORD
docker compose up -d

# 2. Secrets (chaîne de connexion)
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

La configuration Auth0 est dans `appsettings.json`. L'OpenAPI et l'interface Scalar sont disponibles en développement.

## Tests

```bash
dotnet test
```

- **Domain** : unitaires (Shouldly)
- **Application** : unitaires (Moq)
- **API** : intégration (WebApplicationFactory + Testcontainers)

Docker doit être lancé pour les tests d'intégration.
