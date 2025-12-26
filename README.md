# ExamenProcomerBackend (.NET 8) – Minimal API + Clean Architecture + CQRS explícito (SIN MediatR)

## Requisitos
- .NET SDK 8.x
- SQL Server 2019 (solo para ejecutar scripts manualmente)

## Estructura
- `/src/ExamenProcomerBackend.API` → Minimal API (sin Controllers)
- `/src/ExamenProcomerBackend.Application` → CQRS explícito (Commands/Queries + Handlers + Validators)
- `/src/ExamenProcomerBackend.Domain` → Entidades
- `/src/ExamenProcomerBackend.Infrastructure` → Dapper + SQL explícito (sin stored procedures)
- `/tests` → xUnit + Moq + FluentAssertions + WebApplicationFactory
- `/database` → scripts SQL

## Ejecutar API
1. Ejecuta scripts en orden:
   - `database/01_create_tables.sql`
   - `database/02_indexes_constraints.sql`
   - `database/03_seed_data.sql`
2. Ajusta `src/ExamenProcomerBackend.API/appsettings.json` → `ConnectionStrings:Default`
3. Ejecuta:
   - `dotnet run --project src/ExamenProcomerBackend.API`

## Tests
- `dotnet test`

**Nota:** Los tests NO usan BD real (no SQL Server / no LocalDB / no Docker).  
- Application.Tests mockea repositorios para validar Handlers y Validators
- Infrastructure.Tests valida SQL y parámetros sin ejecutar SQL
- API.Tests usa WebApplicationFactory y mockea Handlers (sin DB)
