# TaskManager API

A RESTful API for task management built with .NET 8, following Clean Architecture principles.

## 🌐 Live Demo
https://taskmanager-api-chwk-d3hkefcac2g4bfcy.eastasia-01.azurewebsites.net/api/tasks

## 🏗️ Architecture
This project follows Clean Architecture with three layers:

```
src/
├── TaskManager.API/            # Web API layer (Controllers, Program.cs)
├── TaskManager.Core/           # Business logic (Entities, Interfaces, Services)
└── TaskManager.Infrastructure/ # Data access (DbContext, Repositories)

tests/
├── TaskManager.UnitTests/        # Unit tests (xUnit + Moq)
└── TaskManager.IntegrationTests/ # Integration tests (WebApplicationFactory)
```

## 🛠️ Tech Stack

| Category | Technology |
|----------|-----------|
| Framework | .NET 8 Web API |
| ORM | Entity Framework Core |
| Database (Local) | SQLite |
| Database (Production) | SQLite provider; connection string supplied by deployment configuration |
| Unit Testing | xUnit + Moq + FluentAssertions |
| Integration Testing | WebApplicationFactory + InMemory Database + FluentAssertions |
| CI/CD | GitHub Actions |
| Cloud | Azure App Service |
| Authentication | JWT Bearer |

## 🚀 API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | /api/auth/login | Login and get token | ❌ |

### Tasks

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | /api/tasks | Get tasks with an optional completion filter | ✅ |
| GET | /api/tasks/{id} | Get task by ID | ✅ |
| POST | /api/tasks | Create a new task | ✅ |
| PUT | /api/tasks/{id} | Update a task | ✅ |
| DELETE | /api/tasks/{id} | Delete a task | ✅ |

### Filter Tasks by Completion Status

`GET /api/tasks` accepts the optional boolean query parameter `isCompleted`:

| Request | Result |
|---------|--------|
| `GET /api/tasks` | All tasks (no filter) |
| `GET /api/tasks?isCompleted=true` | Completed tasks only |
| `GET /api/tasks?isCompleted=false` | Incomplete tasks only |

Omit `isCompleted` to return all tasks. All task requests require a valid JWT bearer token.

## 🚨 Error Handling

All errors return a consistent JSON format:

```json
{
  "status": 404,
  "message": "Task with id 99 was not found",
  "timestamp": "2026-05-08T10:00:00Z"
}
```

| Status Code | Situation |
|-------------|-----------|
| 400 | Validation error (e.g. missing title) |
| 401 | Unauthorized (invalid credentials or missing token) |
| 404 | Resource not found |
| 500 | Unexpected server error |

## 🔐 Authentication

This API uses JWT Bearer authentication.

1. Login to get a token:

```json
POST /api/auth/login
{
  "username": "your-username",
  "password": "your-password"
}
```

2. Use the token in subsequent requests:

```
Authorization: Bearer <your-token>
```

## ⚙️ CI/CD Pipeline

```
Pull Request → Build & Test (GitHub Actions)
                    ↓
Merge to main → Build & Test → Deploy to Azure
```

Pushes to `main` or `develop`, and pull requests targeting either branch, trigger automated builds, unit tests, and integration tests.
A push to `main` deploys to Azure App Service after the build and tests pass.

## 🏃 Run Locally

### Prerequisites

- .NET 8 SDK
- Optional IDE: Visual Studio Code or Visual Studio 2022

### Steps

```bash
# Clone the repository
git clone https://github.com/ChiaChiaWei/TaskManager.git
cd TaskManager

# Run the API
dotnet run --project src/TaskManager.API
```

Once the API starts, find the `Now listening on:` URL in the terminal and append `/swagger` to open Swagger UI in your browser. For example, if the URL is `http://localhost:5125`, open `http://localhost:5125/swagger`.

Swagger UI is available in the `Development` environment. The local launch profiles in `launchSettings.json` set this environment automatically.

## 🧪 Testing

| Type | Project | Count |
|------|---------|-------|
| Unit Tests | TaskManager.UnitTests | 10 tests |
| Integration Tests | TaskManager.IntegrationTests | 8 tests |

### Run Tests
```bash
dotnet test TaskManager.sln
```

## 📁 Branch Strategy

```
main    ← Production, auto-deploys to Azure
└── develop ← Development branch
    └── feature/* ← Feature branches
```
