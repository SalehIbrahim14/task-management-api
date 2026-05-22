# Backend .NET Developer — Technical Assessment Requirements

## Objective

Build a small, scalable **Project & Task Management API** that demonstrates clean architecture, proper API design, and secure authentication.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET 9 / ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Auth | JWT Authentication |
| Architecture | Clean Architecture |

---

## Functional Requirements

### 1. Authentication

| Endpoint | Description |
|---|---|
| `POST /auth/register` | Register a new user |
| `POST /auth/login` | Login and receive JWT token |

---

### 2. Projects Module

| Endpoint | Description |
|---|---|
| `POST /projects` | Create a new project |
| `GET /projects` | Get all projects |
| `GET /projects/{id}` | Get project by ID |
| `PUT /projects/{id}` | Update a project |
| `DELETE /projects/{id}` | Delete a project |

**Project Model:**

```
Id          : Guid / int
Name        : string (required)
Description : string
CreatedAt   : DateTime
```

---

### 3. Tasks Module

| Endpoint | Description |
|---|---|
| `POST /projects/{projectId}/tasks` | Create a task under a project |
| `PATCH /tasks/{id}/status` | Update task status |
| `GET /projects/{projectId}/tasks` | Get all tasks for a project |
| `DELETE /tasks/{id}` | Delete a task |

**Task Model:**

```
Id          : Guid / int
Title       : string (required)
Description : string
Status      : enum (e.g. Todo, InProgress, Done)
DueDate     : DateTime
Priority    : enum (e.g. Low, Medium, High)
ProjectId   : FK → Project
```

---

## Architecture Requirements

The solution must demonstrate:

- **Clean Architecture** — Domain / Application / Infrastructure / API layers
- **Dependency Injection** — via built-in .NET DI container
- **SOLID Principles** — throughout all layers
- **DTOs** — separate request/response models from domain entities
- **Global Exception Handling** — centralised middleware
- **Validation** — input validation on all endpoints (FluentValidation recommended)

---

## Bonus / Optional Features

| Feature | Notes |
|---|---|
| CQRS + MediatR | Commands & Queries via MediatR |
| Docker | `Dockerfile` + `docker-compose.yml` |
| Unit Tests | xUnit / NUnit with mocked dependencies |
| Redis | Caching layer |
| Generic Response Wrapper | Consistent `ApiResponse<T>` envelope |
| Role-based Authorization | e.g. Admin / User roles |
| API Versioning | `/api/v1/...` |

---

## Deliverables Checklist

- [ ] GitHub repository (public or with access granted)
- [ ] `README.md` with setup instructions and architecture overview
- [ ] EF Core database migration files
- [ ] Postman Collection **or** Swagger documentation (`/swagger`)

---

## Evaluation Criteria

| Criterion | Weight |
|---|---|
| Code quality & naming conventions | High |
| Clean Architecture implementation | High |
| Project structure | High |
| API design | Medium |
| Error handling | Medium |
| Database design | Medium |
| Maintainability | Medium |
| Git commit quality | Low–Medium |

---

> **Note:** Code quality and architecture are more important than extra features. Ensure the project runs successfully before submission.
