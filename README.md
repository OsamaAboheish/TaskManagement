# Project & Task Management API

ASP.NET Core Web API (.NET 9) with Clean Architecture, Entity Framework Core, SQL Server, and JWT authentication.

## Features

- User registration and login (JWT)
- CRUD for projects (scoped per user)
- Tasks per project: create, list, update status, delete

## Architecture

```
TaskManagement.Api          → Controllers, middleware, Swagger, JWT pipeline
TaskManagement.Application  → DTOs, interfaces, validators, exceptions
TaskManagement.Infrastructure → EF Core, JWT token service, application services
TaskManagement.Domain       → Entities and enums
```

**Dependency rule:** dependencies point inward. Domain has no external dependencies.

**Note:** Application services (`AuthService`, `ProjectService`, `TaskService`) live in Infrastructure for pragmatic delivery. Interfaces are defined in Application so the API depends on abstractions.

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server or LocalDB (default connection uses LocalDB)

## Configuration (required)

JWT signing key is **not** stored in appsettings. Set it via User Secrets (development) or environment variables (production):

```bash
cd src/TaskManagement.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YourSuperSecretKey_AtLeast32Characters!"
```

Optional override for connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
```

The API validates at startup that `Jwt:Key` is at least 32 characters and not a placeholder.

**Important:** Never commit JWT keys to source control.

## Database

```bash
dotnet ef database update --project src/TaskManagement.Infrastructure --startup-project src/TaskManagement.Api
```

## Run

```bash
dotnet run --project src/TaskManagement.Api
```

- HTTP: `http://localhost:5272`
- Swagger UI (Development): `http://localhost:5272/swagger`

## Authentication flow

1. `POST /api/auth/register` with `{ "email", "password", "fullName?" }`
   - Password: min 8 chars, uppercase, lowercase, digit
2. `POST /api/auth/login` with `{ "email", "password" }`
3. Copy `token` from the response
4. In Swagger: **Authorize** → enter `Bearer {your-token}`

## API Endpoints

| Area | Method | Route |
|------|--------|-------|
| Auth | POST | `/api/auth/register` |
| Auth | POST | `/api/auth/login` |
| Projects | POST | `/api/projects` |
| Projects | GET | `/api/projects` |
| Projects | GET | `/api/projects/{id}` |
| Projects | PUT | `/api/projects/{id}` |
| Projects | DELETE | `/api/projects/{id}` |
| Tasks | POST | `/api/projects/{projectId}/tasks` |
| Tasks | GET | `/api/projects/{projectId}/tasks` |
| Tasks | PATCH | `/api/tasks/{id}/status` |
| Tasks | DELETE | `/api/tasks/{id}` |

Protected endpoints require JWT Bearer authentication.

## Error handling

All errors (including JWT 401/403) return a unified JSON shape:

```json
{
  "success": false,
  "message": "Error description",
  "errors": { "PropertyName": ["detail"] }
}
```

| Status | Scenario |
|--------|----------|
| 400 | Validation errors / invalid task status |
| 401 | Missing or invalid JWT / invalid login |
| 403 | Forbidden |
| 404 | Resource not found (includes cross-user access) |
| 409 | Duplicate email on register |
| 500 | Unexpected server error |

## Testing

```bash
dotnet test
```

## Project structure

```
TaskManagement.sln
src/
  TaskManagement.Domain/
  TaskManagement.Application/
  TaskManagement.Infrastructure/
  TaskManagement.Api/
tests/
  TaskManagement.UnitTests/
```

## Submission checklist

- [x] User-scoped project/task access
- [x] FluentValidation on all request DTOs
- [x] Global exception middleware + unified JWT error responses
- [x] JWT via User Secrets (no committed secrets)
- [x] EF Core migrations with indexes and cascade delete
- [x] Unit tests for auth and ownership
