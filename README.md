# Task Management API

REST API for managing projects and their tasks, with JWT login and admin permissions.

Built with ASP.NET Core (.NET 10), SQL Server, EF Core (Database First), CQRS with MediatR, and FluentValidation.

## Run it locally

You need the .NET 10 SDK and a local SQL Server. Run every command from the solution folder.

1. Create the database. **This drops and recreates the tables if they already exist.**

   ```powershell
   sqlcmd -S localhost -E -C -i src\TaskManagement.Api\Database\01_CreateDatabase.sql
   ```

   If your server is not `localhost`, also change `ConnectionStrings:DefaultConnection` in `src/TaskManagement.Api/appsettings.json`.

2. Set the secrets. The API does not start without `Jwt:Key`, which must be at least 32 characters.

   ```powershell
   dotnet user-secrets set "Jwt:Key" "<long random string>" --project src/TaskManagement.Api
   dotnet user-secrets set "AdminSeed:Email" "<admin email>" --project src/TaskManagement.Api
   dotnet user-secrets set "AdminSeed:Password" "<admin password>" --project src/TaskManagement.Api
   ```

   The two `AdminSeed` values are optional. When both are set, that admin user is created at startup.

3. Start the API and open <http://localhost:5080/swagger>.

   ```powershell
   dotnet run --project src/TaskManagement.Api --launch-profile http
   ```

To call protected endpoints in Swagger, log in, choose **Authorize**, and paste the token without the word `Bearer`.

## Endpoints

| Method | Route | Who can call it |
| --- | --- | --- |
| POST | `/api/auth/register` | Anyone |
| POST | `/api/auth/login` | Anyone |
| GET | `/api/auth/me` | Logged-in users |
| GET | `/api/projects` | Logged-in users |
| GET | `/api/projects/{id}` | Logged-in users |
| POST | `/api/projects` | Logged-in users |
| PUT | `/api/projects/{id}` | Project owner or admin |
| DELETE | `/api/projects/{id}` | Admin |
| GET | `/api/projects/details` | Admin |
| GET, POST | `/api/projects/{projectId}/tasks` | Logged-in users |
| GET, PUT, DELETE | `/api/projects/{projectId}/tasks/{id}` | Logged-in users |

The task list accepts `pageNumber`, `pageSize` (maximum 50) and `status` (`Todo`, `InProgress` or `Done`).

Errors are returned as ProblemDetails JSON. Requests without a valid token get an empty 401 response, and role or policy failures get an empty 403.

## Projects

| Project | Responsibility |
| --- | --- |
| `TaskManagement.Api` | Controllers, middleware and startup |
| `TaskManagement.AppServices` | Services the controllers call, and JWT creation |
| `TaskManagement.Command` | Writes: commands, handlers and validators |
| `TaskManagement.Queries` | Reads: queries and handlers |
| `TaskManagement.DTO` | Request and response models, and paging |
| `TaskManagement.Infrastructure` | DbContext, entities, repositories and Unit of Work |
| `TaskManagement.Resources` | Shared constants and exceptions |

Request flow: controller → AppService → MediatR → validation → handler → Unit of Work → repository → SQL Server.
