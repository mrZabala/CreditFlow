# CreditFlow

CreditFlow is a learning-focused credit management Web API built with modern .NET. It provides a foundation for managing users, authentication, loans, installments, payments, and collection actions through a structured and maintainable backend.

The architecture used in this project was introduced to me during one of my professional roles. Its separation of responsibilities and practical value made a strong impression, so I have continued studying it and applying it consistently in CreditFlow. This repository is the result of that ongoing practice: a real-world-inspired project where architectural decisions can be explored, refined, and documented over time.

## Purpose

CreditFlow is intended to serve as:

- A backend foundation for credit and loan-management workflows.
- A practical exercise in layered architecture and dependency management.
- A reference project for authentication, persistence, service composition, and API design in ASP.NET Core.
- A continuously evolving space for applying software engineering practices to a domain with clear business rules.

The current API includes user registration, login, current-user lookup, JWT-based authentication, health checks, database seeding, and the domain model required to extend the credit workflow. Additional lending and collection capabilities can be added without coupling controllers directly to persistence concerns.

## Architecture

CreditFlow follows a layered architecture with explicit responsibilities:

```text
CreditFlow                         ASP.NET Core API
		|
		+--> BussinesLogic          Application services, DTOs, mappings, business rules
		|         |
		|         +--> DataAccess   EF Core DbContext, repositories, configurations, seeding
		|
		+--> Domain                 Entities and domain-oriented models
		+--> Common                 Shared results, pagination, and cross-cutting models
```

The dependency direction is intentional: **BussinesLogic depends on DataAccess**, while DataAccess does not depend on BussinesLogic. This keeps orchestration and business behavior above infrastructure concerns and prevents the persistence layer from depending on higher-level application services.

> The `BussinesLogic` project name is retained for compatibility with the current solution structure. It is the project’s existing name, including its spelling.

### Project responsibilities

| Project | Responsibility |
| --- | --- |
| `CreditFlow` | HTTP endpoints, middleware, authentication, Swagger/OpenAPI, CORS, and application startup |
| `CreditFlow.Service` | Business services, DTOs, dependency injection, and application orchestration |
| `CreditFlow.DataAccess` | Entity Framework Core, SQL Server persistence, repositories, entity configurations, and seed data |
| `CreditFLow.Domain` | Domain entities and domain-level contracts |
| `CreditFlow.Common` | Shared operation results, error responses, and pagination models |

## Technology stack

- **.NET 10** and **ASP.NET Core Web API**
- **C#** with nullable reference types and implicit usings enabled
- **Entity Framework Core 10** with **SQL Server**
- **JWT Bearer authentication** and authorization
- **Swagger/OpenAPI** through Swashbuckle
- **Serilog** with file logging and request logging
- **AutoMapper** for object mapping
- **Visual Studio** or the .NET CLI

## API overview

The currently available authentication endpoints are:

| Method | Route | Description | Access |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Register a user | Anonymous |
| `POST` | `/api/auth/login` | Authenticate a user and obtain a JWT | Anonymous |
| `GET` | `/api/auth/me` | Retrieve the authenticated user | JWT required |
| `GET` | `/hc` | Check application health | Public |
| `GET` | `/` | Verify that the API is running | Public |

When running in the Development environment, the interactive API documentation is available at `/swagger`.

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- A development environment such as Visual Studio 2026 or the .NET CLI

### Configure the application

Update `CreditFlow/appsettings.json` or use environment variables/user secrets for local values. At minimum, configure:

- `ConnectionStrings:CreditFlow` for the SQL Server connection.
- `Jwt:Key` with a strong development signing key.
- `Seed:Enabled` and `Seed:AdminPassword` if initial data seeding is required.

Do not commit passwords, signing keys, or production connection strings. Prefer user secrets, environment variables, or a local settings file excluded by `.gitignore`.

### Run the API

From the repository root:

```powershell
dotnet restore CreditFlow.slnx
dotnet build CreditFlow.slnx
dotnet run --project CreditFlow/CreditFlow.csproj
```

Then open `https://localhost:<port>/swagger` using the HTTPS URL displayed by the application.

### Database migrations

After configuring a valid SQL Server connection, create or apply migrations with the EF Core CLI as needed:

```powershell
dotnet ef database update --project CreditFlow.DataAccess/CreditFlow.DataAccess.csproj --startup-project CreditFlow/CreditFlow.csproj
```

## Engineering practices

CreditFlow is developed with the following practices in mind:

- Keep dependencies flowing from higher-level application behavior toward infrastructure, never the reverse.
- Keep controllers thin and delegate business operations to application services.
- Use DTOs at the API boundary instead of exposing persistence entities directly.
- Centralize persistence mapping in EF Core entity configurations.
- Use repository abstractions where they provide a useful boundary around data access.
- Enable nullable reference types and preserve asynchronous I/O with cancellation support.
- Apply global exception handling, structured logging, and health checks for operational visibility.
- Protect authenticated endpoints with JWT and keep secrets outside source control.
- Document the API with Swagger/OpenAPI so endpoints can be explored and integrated consistently.
- Validate changes with restore, build, and relevant automated tests before committing.

## Repository hygiene

The repository includes a root `.gitignore` for Visual Studio state, `.NET` build output, test artifacts, local secrets, and logs. Source files, project files, configuration templates, and documentation remain trackable. Use small, focused commits with descriptive messages and review `git status` before committing.

## Project status

CreditFlow is an evolving implementation and learning project. Its architecture and foundational infrastructure are in place, while additional credit, payment, installment, and collection use cases can continue to be implemented on top of them.

## License

No license has been selected for this repository yet. Add a license before distributing or reusing the project publicly.
