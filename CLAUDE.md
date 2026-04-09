# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build

# Run the API (from repo root)
dotnet run --project src/WebAPI/CleanArchitecture.WebAPI.csproj

# Add an EF Core migration
dotnet ef migrations add <MigrationName> \
  --project src/Infrastructure/CleanArchitecture.Infrastructure.csproj \
  --startup-project src/WebAPI/CleanArchitecture.WebAPI.csproj

# Remove the last migration
dotnet ef migrations remove \
  --project src/Infrastructure/CleanArchitecture.Infrastructure.csproj \
  --startup-project src/WebAPI/CleanArchitecture.WebAPI.csproj

# Apply migrations to the database manually
dotnet ef database update \
  --project src/Infrastructure/CleanArchitecture.Infrastructure.csproj \
  --startup-project src/WebAPI/CleanArchitecture.WebAPI.csproj
```

Swagger UI is available at `https://localhost:<port>/swagger` when running in Development.

## Architecture

Four projects following Clean Architecture dependency rules (outer layers depend on inner, never the reverse):

```
Domain  ←  Application  ←  Infrastructure
                ↑                ↑
                └──── WebAPI ────┘
```

| Project | Responsibility |
|---|---|
| `Domain` | Entities, base types. No dependencies. |
| `Application` | CQRS commands/queries, validators, `IApplicationDbContext` interface. Depends on Domain + EF Core (for `DbSet<T>`). |
| `Infrastructure` | `ApplicationDbContext`, entity configurations, DI wiring. Implements Application interfaces. |
| `WebAPI` | Controllers, middleware, `Program.cs`. Composes everything via DI. |

## Key patterns

**Adding a new feature** — create a folder under `src/Application/Features/<Entity>/` and follow the existing pattern:
- `Commands/<Action>/` — command record + handler + validator (FluentValidation)
- `Queries/<Action>/` — query record + handler + DTO record
- Each handler receives `IApplicationDbContext` via constructor injection.
- Validators are auto-registered and run as a MediatR pipeline behavior (`ValidationBehavior<,>`), throwing `Application.Common.Exceptions.ValidationException` before the handler executes.

**Adding a new entity**
1. Add the entity class in `src/Domain/Entities/`, inheriting `BaseEntity`.
2. Add `DbSet<T>` to `IApplicationDbContext` and `ApplicationDbContext`.
3. Add an `IEntityTypeConfiguration<T>` in `src/Infrastructure/Persistence/Configurations/`.
4. Create a new EF migration.

**Error handling** — `ExceptionHandlingMiddleware` in WebAPI maps:
- `Application.Common.Exceptions.ValidationException` → 400 with an `errors` dictionary keyed by field name
- `Application.Common.Exceptions.NotFoundException` → 404
- everything else → 500

**Database** — SQLite, file `cleanarchitecture.db` next to the WebAPI binary. `EnsureCreated()` runs on startup (dev-friendly; switch to `Migrate()` once you have a real migration history to maintain).

## Package versions

All EF Core packages are pinned to `9.0.4` to match .NET 9 (the NuGet-latest EF Core 10.x requires .NET 10).
