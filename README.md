# Crestfield University Student Portal API

A back-end API for Crestfield University's student portal. It handles login,
student and lecturer records, course registration, results and GPA.

## Tech stack

- .NET 10 / ASP.NET Core Web API (controllers)
- Microsoft SQL Server + Entity Framework Core (coming in Phase 3)
- Swagger UI for API documentation

## Project structure

| Project | Layer | Responsibility |
| --- | --- | --- |
| SchoolPortal.Api | Presentation | Controllers, request/response handling |
| SchoolPortal.Business | Business | University rules (units, grades, access) |
| SchoolPortal.Data | Data access | Talks to SQL Server |
| SchoolPortal.Models | Shared | Entities and DTOs |

## How to run

1. Install the .NET 10 SDK.
2. From the solution folder, run:

   ```bash
   dotnet run --project SchoolPortal.Api
   ```

3. Open `http://localhost:5148/swagger` to see and try the endpoints.

## Progress

- [x] Phase 1: Solution setup, layers, Swagger, status endpoint
- [x] Phase 2: Courses (in-memory CRUD with validation)
- [ ] Phase 3: SQL Server and Entity Framework Core