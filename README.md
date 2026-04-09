# Clean Architecture — .NET 9 Web API

A production-ready Web API template built with Clean Architecture principles.

## Stack

| Concern | Library |
|---|---|
| Framework | ASP.NET Core 9 |
| CQRS / Mediator | MediatR 14 |
| Validation | FluentValidation 12 |
| ORM | EF Core 9 + SQLite |
| API Docs | Swashbuckle (Swagger) |

## Project layout

```
src/
├── Domain          # Entities, base types — no dependencies
├── Application     # CQRS features, validators, interfaces
├── Infrastructure  # EF Core DbContext, migrations
└── WebAPI          # Controllers, middleware, DI composition
```

Dependencies only flow inward: `WebAPI → Application ← Infrastructure`, both pointing at `Domain`.

## Getting started

```bash
dotnet run --project src/WebAPI/CleanArchitecture.WebAPI.csproj
```

Swagger UI: `https://localhost:<port>/swagger`

The SQLite database (`cleanarchitecture.db`) is created automatically on first run.

## Adding a feature

1. Create `src/Application/Features/<Entity>/Commands/<Action>/` with a command record, handler, and FluentValidation validator.
2. Create `src/Application/Features/<Entity>/Queries/<Action>/` with a query record, handler, and DTO.
3. Add a controller action that calls `ISender.Send(...)`.
4. If a new entity is involved, add it to `Domain`, wire up `IApplicationDbContext`, add an `IEntityTypeConfiguration`, and run `dotnet ef migrations add`.

Validation runs automatically via the MediatR pipeline — no manual calls needed in handlers.

## EF Core migrations

```bash
# Add migration
dotnet ef migrations add <Name> \
  --project src/Infrastructure/CleanArchitecture.Infrastructure.csproj \
  --startup-project src/WebAPI/CleanArchitecture.WebAPI.csproj

# Apply
dotnet ef database update \
  --project src/Infrastructure/CleanArchitecture.Infrastructure.csproj \
  --startup-project src/WebAPI/CleanArchitecture.WebAPI.csproj
```
