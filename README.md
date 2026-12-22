# TaskManager API

A RESTful API for task management built with .NET 10, following Clean Architecture principles.

## 🌐 Production API

HTTPS Base URL: `https://<your-app-name>.azurewebsites.net`

All Tasks endpoints (`/api/tasks` and `/api/tasks/{id}`) require a valid JWT bearer token. Use `POST /api/auth/login` to obtain a token before sending task requests.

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
| Framework | .NET 10 Web API |
| ORM | Entity Framework Core |
| Database (Local) | SQLite |
| Database (Production) | Azure SQL (EF Core SQL Server provider) |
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

## 📮 Testing with Postman

### Environment Variables

Create two Postman environments, `Local` and `Production`, with the following variables:

| Variable | Local | Production |
|----------|-------|------------|
| `baseUrl` | `http://localhost:5125` | `https://<your-app-name>.azurewebsites.net` |
| `username` | `<local-username>` | `<production-username>` |
| `password` | `<local-password>` | `<production-password>` |
| `token` | Leave empty initially | Leave empty initially |

Replace the placeholders with the credentials configured for each environment. Keep credential and token values local to Postman and do not share or commit them. Select the appropriate environment before sending requests.

### Login and Save the JWT

1. Create a `POST {{baseUrl}}/api/auth/login` request with Authorization set to **No Auth**.
2. Select **Body → raw → JSON** and enter:

```json
{
  "username": "{{username}}",
  "password": "{{password}}"
}
```

3. Under **Scripts → Post-response**, add the following script to save the JWT automatically in the active environment:

```javascript
if (pm.response.code === 200) {
    const response = pm.response.json();
    pm.environment.set("token", response.token);
} else {
    pm.environment.unset("token");
}
```

4. Send the login request. For subsequent Tasks requests (for example, `GET {{baseUrl}}/api/tasks`), select **Authorization → Bearer Token** and enter `{{token}}`.

Tokens expire after one hour. Run the login request again when the token expires.

## ⚙️ CI/CD Pipeline

```
Pull Request → Build & Test (GitHub Actions)
                    ↓
Merge to main → Build & Test → Deploy to Azure
```

Pushes to `main` or `develop`, and pull requests targeting either branch, trigger automated builds, unit tests, and integration tests.
A push to `main` deploys to Azure App Service after the build and tests pass.

## ☁️ Azure App Service Configuration

In the Azure portal, open the App Service and go to **Settings → Environment variables**. Configure the JWT settings and the database connection in their respective tabs.

### App Settings

Add the following entries under **App settings**:

| Name | Value |
|------|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Jwt__Issuer` | `<jwt-issuer>` |
| `Jwt__Audience` | `<jwt-audience>` |
| `Jwt__Key` | `<secret-signing-key>` |
| `Jwt__Username` | `<production-username>` |
| `Jwt__Password` | `<production-password>` |

The double underscore (`__`) maps to nested ASP.NET Core configuration keys, such as `Jwt:Key`. Use a strong, randomly generated signing key of at least 32 bytes for HS256.

### Connection Strings

Add the Azure SQL database connection under **Connection strings**:

| Name | Type | Value |
|------|------|-------|
| `DefaultConnection` | SQLAzure | Azure SQL connection string |

Example connection string using placeholders:

```text
Server=tcp:<sql-server>.database.windows.net,1433;Database=<database-name>;User ID=<sql-username>;Password=<sql-password>;Encrypt=True;TrustServerCertificate=False;
```

Use `DefaultConnection` as the name. ASP.NET Core reads it through `GetConnectionString("DefaultConnection")` as `ConnectionStrings:DefaultConnection`. Keep production credentials in App Service configuration or Azure Key Vault.

The Production environment uses Azure SQL, while Development uses SQLite. Production does not create the database schema on startup. If the database is new, apply `docs/sql/initial-create-sqlserver.sql` before deploying the API.

Save the settings in Azure App Service to apply the configuration.

## 🏃 Run Locally

### Prerequisites

- .NET 10 SDK
- Optional IDE: Visual Studio Code or Visual Studio 2026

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
| Integration Tests | TaskManager.IntegrationTests | 13 tests |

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
