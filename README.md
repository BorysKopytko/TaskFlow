# TaskFlow

Task manager built with Angular, ASP.NET Core Web API, and MSSQL.

## Tech Stack (Planned)

- **Backend:** .NET 11, ASP.NET Core Web API, EF Core, SQL Server
- **Frontend:** Angular, TypeScript
- **Testing:** xUnit, frontend unit tests
- **Tools:** Git, Docker

## Features (MVP)

- [ ] CRUD operations for tasks
- [ ] Categories
- [ ] Search and filtering
- [ ] Mark tasks as completed

## Project Structure

- `/backend` – Web API
- `/frontend` – Angular application
- `/docs` – Notes and diagrams

## Roadmap

- [x] **Day 1:** Repository setup, project structure, domain model
- [x] **Day 3:** Web API with in-memory CRUD
- [ ] **Day 4:** EF Core + MSSQL
- [ ] **Day 5:** Clean Architecture + unit tests
- [ ] **Day 6–7:** Angular UI + integration
- [ ] **Day 8:** Docker + polish

## Running the Project

**API documentation:** [Scalar](http://localhost:port/scalar) (available at `/scalar`)

**Run the backend:**

```bash
dotnet run --project backend/TaskFlow.Api
```