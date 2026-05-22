# Task Management API

A **Project & Task Management REST API** built with **.NET 9 / ASP.NET Core**, demonstrating Clean Architecture, CQRS with MediatR, JWT authentication, and Redis caching.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET 9 / ASP.NET Core Web API |
| ORM | Entity Framework Core 9 |
| Database | SQL Server |
| Auth | JWT + ASP.NET Core Identity |
| Messaging | MediatR (CQRS) |
| Validation | FluentValidation |
| Caching | Redis (StackExchange.Redis) |
| API Docs | Swagger / OpenAPI |
| Testing | xUnit + Moq + FluentAssertions |
| Containers | Docker + docker-compose |

---

## Architecture

```
src/
├── TaskManagement.Domain/           # Entities, enums, repository interfaces
├── TaskManagement.Application/      # CQRS handlers, validators, DTOs, interfaces
├── TaskManagement.Infrastructure/   # EF Core, Identity, JWT, Redis, repositories
└── TaskManagement.API/              # Controllers, middleware, Program.cs

tests/
└── TaskManagement.Application.Tests/  # Unit tests (handlers)
```

### Dependency Direction
```
API → Application → Domain
        ↑
 Infrastructure
```

---

## Setup — Local (SQL Server required)

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)
- SQL Server running on `localhost` with user `sa` / password `sa@123456`
- Redis running on `localhost:6379`

### Steps

```bash
# 1. Clone and navigate
git clone <repo-url>
cd task-management-api

# 2. Restore packages
dotnet restore

# 3. Run (migrations apply automatically on startup)
dotnet run --project src/TaskManagement.API
```

Open Swagger UI at `https://localhost:{port}/swagger`

---

## Setup — Docker

```bash
docker-compose up --build
```

API available at `http://localhost:8080/swagger`

> SQL Server and Redis spin up automatically with health-check ordering.

---

## API Endpoints

### Authentication

| Method | Route | Description |
|---|---|---|
| POST | `/api/v1/auth/register` | Register a new user |
| POST | `/api/v1/auth/login` | Login and receive JWT token |

### Projects (requires `Authorization: Bearer <token>`)

| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/projects` | List all projects |
| GET | `/api/v1/projects/{id}` | Get project by ID |
| POST | `/api/v1/projects` | Create project |
| PUT | `/api/v1/projects/{id}` | Update project |
| DELETE | `/api/v1/projects/{id}` | Delete project (**Admin only**) |

### Tasks (requires `Authorization: Bearer <token>`)

| Method | Route | Description |
|---|---|---|
| GET | `/api/v1/projects/{projectId}/tasks` | Get tasks for a project |
| POST | `/api/v1/projects/{projectId}/tasks` | Create task in project |
| PATCH | `/api/v1/tasks/{id}/status` | Update task status |
| DELETE | `/api/v1/tasks/{id}` | Delete task (**Admin only**) |

---

## Usage Example

```bash
# Register
curl -X POST https://localhost:5001/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"Pass123!","fullName":"John Doe"}'

# Login — copy the token from the response
curl -X POST https://localhost:5001/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"Pass123!"}'

# Create project
curl -X POST https://localhost:5001/api/v1/projects \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"name":"My Project","description":"Optional description"}'
```

---

## Configuration

Update `src/TaskManagement.API/appsettings.json` for your environment:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagementDb;User Id=sa;Password=sa@123456;TrustServerCertificate=True",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "SecretKey": "TaskManagementSuperSecretKey_2024_MustBe32Chars!",
    "Issuer": "TaskManagementAPI",
    "Audience": "TaskManagementAPIClients",
    "ExpiryMinutes": 60
  }
}
```

---

## Running Tests

```bash
dotnet test
```

9 unit tests covering:
- `CreateProjectCommandHandler`
- `CreateTaskCommandHandler`
- `LoginCommandHandler`

---

## Key Design Decisions

- **CQRS via MediatR** — all business logic isolated in command/query handlers
- **ValidationBehavior pipeline** — FluentValidation runs automatically before every handler
- **Global Exception Middleware** — maps domain exceptions to HTTP status codes consistently
- **Redis caching** — project and task lists cached for 5 minutes, invalidated on mutations
- **Role-based auth** — `Admin` and `User` roles seeded; delete endpoints restricted to Admin
- **ApiResponse\<T\> envelope** — every response wrapped in `{ success, message, data, errors }`
- **EF Core Fluent API** — entity configuration isolated in `IEntityTypeConfiguration` classes
