# Products API — .NET Clean Architecture

A production-shaped ASP.NET Core Web API for managing a product catalogue, organised with
**Clean Architecture**. The goal of the project is not the product CRUD itself: it is to show
how the dependency rule, dependency inversion and testability are enforced in a real .NET
solution, layer by layer.

<p>
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white">
  <img alt="ASP.NET Core" src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?logo=dotnet&logoColor=white">
  <img alt="EF Core 10" src="https://img.shields.io/badge/EF%20Core-10-512BD4?logo=dotnet&logoColor=white">
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white">
  <img alt="xUnit" src="https://img.shields.io/badge/tests-xUnit%202.9-5C2D91">
  <img alt="OpenAPI" src="https://img.shields.io/badge/OpenAPI-Scalar-6E56CF">
  <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-green">
</p>

> All figures below (build, tests, endpoints) were verified by building and running the solution
> described in this document.

---

## Table of contents

- [Architecture](#architecture)
- [Layer responsibilities](#layer-responsibilities)
- [Project structure](#project-structure)
- [Technologies](#technologies)
- [Getting started](#getting-started)
- [Database configuration](#database-configuration)
- [API endpoints](#api-endpoints)
- [Tests](#tests)
- [Design decisions](#design-decisions)
- [Future improvements](#future-improvements)

---

## Architecture

The dependency rule is the core of Clean Architecture: **source code dependencies only ever
point inwards**. The domain knows nothing about EF Core or HTTP; the application layer knows
nothing about SQL Server; the infrastructure layer implements the ports declared by the
application layer.

```mermaid
flowchart TD
    subgraph Presentation["Presentation — ProductsAPI"]
        C["ProductsController<br/>GlobalExceptionHandler"]
    end

    subgraph Application["Application — ApplicationLayer"]
        S["ProductService<br/>use cases"]
        P["IProductRepository<br/>(port)"]
        D["DTOs + validation"]
    end

    subgraph Domain["Domain — DomainLayer"]
        E["Product aggregate<br/>invariants<br/>DomainException"]
    end

    subgraph Infrastructure["Infrastructure — InfrastructureLayer"]
        R["ProductRepository<br/>(adapter)"]
        DB["ApplicationDbContext<br/>EF Core + SQL Server"]
    end

    C --> S
    C --> D
    S --> P
    S --> E
    P -. implemented by .-> R
    R --> DB
    R --> E
    DB --> E

    classDef domain fill:#512BD4,color:#fff,stroke:#3c1f8a
    classDef app fill:#7c3aed,color:#fff,stroke:#5b21b6
    classDef infra fill:#0f766e,color:#fff,stroke:#115e59
    classDef pres fill:#1d4ed8,color:#fff,stroke:#1e3a8a
    class E domain
    class S,P,D app
    class R,DB infra
    class C pres
```

Runtime request flow:

```mermaid
sequenceDiagram
    participant Client
    participant API as ProductsController
    participant App as ProductService
    participant Dom as Product
    participant Repo as ProductRepository (EF Core)
    participant SQL as SQL Server

    Client->>API: POST /api/products
    API->>API: DataAnnotations validation ([ApiController])
    API->>App: CreateAsync(CreateProductDto)
    App->>Dom: Product.Create(...)
    Dom-->>App: DomainException if an invariant is broken
    App->>Repo: AddAsync(product)
    Repo->>SQL: INSERT + SaveChangesAsync
    App-->>API: ProductDto
    API-->>Client: 201 Created + Location header
```

## Layer responsibilities

| Layer | Project | Depends on | Responsibility |
| --- | --- | --- | --- |
| Domain | `DomainLayer` | *nothing* | `Product` aggregate, invariants, `DomainException`. No EF Core, no ASP.NET Core. |
| Application | `ApplicationLayer` | `DomainLayer` | Use cases (`ProductService`), DTOs, validation, the `IProductRepository` port, mapping. |
| Infrastructure | `InfrastructureLayer` | `ApplicationLayer`, `DomainLayer` | EF Core `DbContext`, entity configuration, migrations, repository adapter, DI registration. |
| Presentation | `ProductsAPI` | `ApplicationLayer`, `InfrastructureLayer` | HTTP endpoints, exception-to-`ProblemDetails` translation, OpenAPI, health checks. |

The composition roots (`AddApplication()`, `AddInfrastructure(configuration)`) keep `Program.cs`
small and stop the API from referencing infrastructure types beyond the registration call.

## Project structure

```
Gestion_Produits/
├── DomainLayer/
│   ├── Entities/Product.cs               # aggregate root + invariants
│   └── Exceptions/DomainException.cs
├── ApplicationLayer/
│   ├── Abstractions/                     # IProductService
│   │   └── Persistence/IProductRepository.cs
│   ├── DTOs/                             # CreateProductDto, UpdateProductDto, ProductDto
│   ├── Exceptions/NotFoundException.cs
│   ├── Mapping/ProductMappingExtensions.cs
│   ├── Services/ProductService.cs
│   └── DependencyInjection.cs
├── InfrastructureLayer/
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   ├── Configurations/ProductConfiguration.cs
│   │   └── DatabaseInitializer.cs
│   ├── Migrations/                       # EF Core migrations
│   ├── Repositories/ProductRepository.cs
│   └── DependencyInjection.cs
├── ProductsAPI/
│   ├── Controllers/ProductsController.cs
│   ├── Middleware/GlobalExceptionHandler.cs
│   ├── Program.cs
│   └── appsettings.json
├── tests/ApplicationLayer.Tests/         # xUnit: domain + use case tests
├── Directory.Build.props                 # shared build settings
└── Gestion_Produits.slnx
```

## Technologies

| Area | Choice |
| --- | --- |
| Runtime | .NET 10 (`net10.0`), ASP.NET Core Web API |
| Persistence | EF Core 10, SQL Server (LocalDB by default) |
| Validation | DataAnnotations (`[ApiController]` automatic 400 responses) |
| Error handling | `IExceptionHandler` + RFC 7807 `ProblemDetails` |
| API docs | Built-in OpenAPI document + Scalar UI |
| Observability | `Microsoft.Extensions.Logging`, `/health` endpoint |
| Tests | xUnit, fake repository (no database required) |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Developer/Express or the official Docker image)

### Build, test and run

```bash
git clone https://github.com/houssinort-ship-it/dotnet-clean-architecture-project.git
cd dotnet-clean-architecture-project

dotnet restore
dotnet build
dotnet test

cd ProductsAPI
dotnet run
```

The API listens on <http://localhost:5074>. In `Development` the demo database is created and
migrated on startup, so a fresh clone works without extra steps.

| URL | Purpose |
| --- | --- |
| `http://localhost:5074/scalar/v1` | Interactive API reference (Scalar) |
| `http://localhost:5074/openapi/v1.json` | OpenAPI document |
| `http://localhost:5074/health` | Liveness probe |

## Database configuration

The connection string is read from `ConnectionStrings:DefaultConnection`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ProductManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

Override it without touching the repository (environment variables win over JSON):

```bash
# Git Bash / Linux / macOS
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=ProductManagementDB;User Id=sa;Password=<password>;TrustServerCertificate=True"
```

```powershell
# PowerShell
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=ProductManagementDB;User Id=sa;Password=<password>;TrustServerCertificate=True"
```

Prefer a containerised database? A one-liner is enough:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<password>" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

Migrations are versioned in `InfrastructureLayer/Migrations`:

```bash
dotnet ef migrations add <Name> --project InfrastructureLayer --startup-project ProductsAPI
dotnet ef database update --project InfrastructureLayer --startup-project ProductsAPI
```

Set `Database:MigrateOnStartup` to `false` if you prefer applying migrations as a deployment step.

## API endpoints

| Method | Route | Description | Success | Errors |
| --- | --- | --- | --- | --- |
| `GET` | `/api/products` | List every product | `200` | – |
| `GET` | `/api/products/{id}` | Get one product | `200` | `404` |
| `POST` | `/api/products` | Create a product | `201` + `Location` | `400` |
| `PUT` | `/api/products/{id}` | Update a product | `204` | `400`, `404` |
| `DELETE` | `/api/products/{id}` | Delete a product | `204` | `404` |

The identifier used by `PUT`/`DELETE` always comes from the route, never from the body, so a
payload cannot target a different product.

Example:

```bash
curl -X POST http://localhost:5074/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Mechanical Keyboard","description":"Hot-swappable, 75% layout","price":129.99,"stock":15}'
```

```json
{"id":4,"name":"Mechanical Keyboard","description":"Hot-swappable, 75% layout","price":129.99,"stock":15}
```

Validation errors follow the standard `application/problem+json` shape:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "Price": ["Price must be greater than 0 and at most 1000000."] }
}
```

Domain and application failures are translated by `GlobalExceptionHandler`:
`DomainException` → `400`, `NotFoundException` → `404`, anything else → `500` (logged, details
never leaked to the client).

## Tests

```bash
dotnet test
```

The suite contains **19 xUnit tests** covering the domain invariants and every use case:

- `Product` cannot be created with an empty name, an out-of-range price or a negative stock.
- A failed `UpdateDetails` leaves the entity untouched.
- `ProductService` maps entities to DTOs, trims input and throws `NotFoundException` for missing rows.
- Repository access is faked, so the tests are fast and require no database.

## Design decisions

- **Invariants live in the entity.** `Product.Create` / `UpdateDetails` are the only ways to
  obtain a valid instance, so validation cannot be forgotten by a new caller.
- **Ports and adapters.** `IProductRepository` is declared in the application layer and
  implemented in infrastructure: the dependency arrow points inwards, not outwards.
- **No EF Core in the domain.** The domain project has zero package references.
- **Explicit mapping.** DTO ↔ entity mapping is a few readable lines instead of a reflection-based
  mapper; the cost is negligible at this size and it keeps the dependencies minimal.
- **Fail fast on configuration.** A missing connection string stops the host with a clear message
  instead of failing later on the first query.
- **Async all the way.** Every I/O path is `async` and accepts a `CancellationToken`.

## Future improvements

- Add pagination, filtering and sorting on `GET /api/products`.
- Add optimistic concurrency (`RowVersion`) to protect concurrent updates of stock.
- Add integration tests (`WebApplicationFactory` + Testcontainers for SQL Server).
- Add authentication/authorization (JWT bearer) for write operations.
- Add structured logging (Serilog) and OpenTelemetry tracing.

## License

Released under the [MIT License](LICENSE).
