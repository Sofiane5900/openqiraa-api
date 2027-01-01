# OpenQiraa

Backend .NET d'un lecteur pour apprendre l'arabe fuṣḥā en français, en lisant de vrais livres libres de droits.

Chaque mot d'un passage est marqué selon son niveau : nouveau, en cours 1 à 4, connu ou ignoré. Tout ce qui est marqué alimente une banque de mots personnelle, et les flashcards sont construites à partir des phrases réellement lues. La V1 vise la boucle complète : lire, marquer, réviser, suivre sa progression.

Le document produit complet (vision, user stories, jalons, risques) est dans [`docs/PRD-OpenQiraa.md`](docs/PRD-OpenQiraa.md).

## État

Le jalon J0 du PRD est terminé : la tranche Lemma existe de bout en bout, des règles du domaine jusqu'aux endpoints HTTP, avec des tests aux trois niveaux. Le jalon suivant (J1, bibliothèque) n'est pas commencé.

Sont déjà en place : l'architecture en couches, l'authentification Auth0 avec les policies d'autorisation, les logs structurés Serilog, la gestion globale des exceptions, et un job en arrière-plan qui enregistre chaque jour le nombre de mots connus par utilisateur (donnée destinée à la future courbe de progression).

## Stack

| Domaine | Choix |
| --- | --- |
| Langage | .NET 10, C# |
| API | ASP.NET Core, controllers |
| Données | EF Core 10, SQL Server 2022 |
| Authentification | Auth0 — l'API valide les JWT, autorisation par policies |
| Logs | Serilog — logs structurés, une ligne par requête |
| Tests | xUnit, Shouldly, Moq, Testcontainers |
| Environnement local | Docker Compose (SQL Server) |
| Versions de packages | Central Package Management (`Directory.Packages.props`) |

## Architecture

```
.
├── OpenQiraa.slnx
├── Directory.Build.props             # propriétés communes (net10.0, nullable, C# latest)
├── Directory.Packages.props          # versions centralisées
├── docker-compose.yml                # SQL Server local
├── docs/
│   └── PRD-OpenQiraa.md
├── src/
│   ├── OpenQiraa.Domain/             # entités et règles métier, sans dépendance
│   ├── OpenQiraa.Application/        # cas d'usage (handlers), dépend du Domain
│   ├── OpenQiraa.Infrastructure/     # EF Core, migrations, jobs
│   └── OpenQiraa.Api/                # controllers, auth, logs, composition
└── tests/
    ├── OpenQiraa.Domain.Tests/            # unitaires, Shouldly
    ├── OpenQiraa.Application.Tests/       # unitaires, Moq
    └── OpenQiraa.Api.IntegrationTests/    # HTTP, Testcontainers + WebApplicationFactory
```

Les dépendances vont vers l'intérieur : le Domain ne référence aucun projet et n'a aucun package ; Application ne connaît la base qu'à travers `IAppDbContext` ; l'Api est la seule couche à connaître Auth0 et Serilog.

## API

Toutes les routes exigent un jeton Auth0 valide. `PUT /definition` exige en plus la permission `write:definitions`.

| Méthode | Route | Rôle | Réponses |
| --- | --- | --- | --- |
| GET | `/api/lemmas/{id}` | Détail d'un lemme (texte, définition, racine) | 200, 401, 404 |
| PUT | `/api/lemmas/{id}/definition` | Modifie la définition | 204, 400, 401, 404 |
| PUT | `/api/lemmas/{id}/status` | Change le statut du mot pour l'utilisateur courant | 204, 400, 401, 404 |

Le 400 couvre le désaccord entre l'id de la route et celui du corps, ainsi que les payloads invalides. Les erreurs du domaine (`DomainException`) sont traduites en 400 par un gestionnaire global d'exceptions ; tout le reste renvoie une 500 avec le contexte loggé.

## Domaine

| Entité | Rôle |
| --- | --- |
| `Root` | Racine consonantique (3 à 5 lettres arabes, unique) |
| `Lemma` | Entrée de vocabulaire : texte arabe, définition, racine |
| `Word` | Forme de mot attachée à un lemme |
| `UserLemma` | Statut d'un lemme pour un utilisateur : Nouveau, En cours 1 à 4, Connu, Ignoré |
| `DailyVocabularyProgress` | Instantané quotidien du nombre de mots connus par utilisateur |
| `ArabicAlphabet` | Validation des lettres arabes et des harakats |

Les invariants sont dans les entités : un constructeur ou une méthode de domaine refuse un état invalide en jetant `DomainException`. C'est cette règle que testent les 109 tests du Domain.

## Lancer en local

Prérequis : le SDK .NET 10 et Docker.

```bash
# 1. Base de données
cp .env.example .env                  # définir MSSQL_SA_PASSWORD
docker compose up -d

# 2. Secrets (chaîne de connexion, jamais commitée)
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

La configuration Auth0 (domaine, audience) est dans `appsettings.json`. En développement, l'OpenAPI et l'interface Scalar sont disponibles.

## Tests

```bash
dotnet test
```

Trois niveaux :

- **Domain** : unitaires, Shouldly — les règles métier et leurs limites (bornes, trims, caractères invalides).
- **Application** : unitaires, Moq — les handlers, avec les dépendances remplacées.
- **API** : intégration — l'application complète démarre dans `WebApplicationFactory` avec un SQL Server jetable (Testcontainers) ; chaque endpoint est testé pour ses cas nominaux, 404, 400 et 401.

Docker doit tourner pour le troisième niveau.
