<div align="center">

# 💳 CreditFlow API

**Modern Credit Management & Loan Portfolio Backend built with .NET 10**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-5C2D91?style=for-the-badge&logo=.net&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0-68217A?style=for-the-badge&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![JWT](https://img.shields.io/badge/Auth-JWT%20Bearer-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Docs-Swagger%20UI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://swagger.io/)

*A structured, layered backend foundation for managing users, authentication, loans, installments, payments, and collection workflows.*

</div>

---

## 📖 Overview & Story

**CreditFlow** is a learning-focused credit management Web API built with modern .NET. 

The architecture used in this project was introduced to me during one of my professional roles. Its clean separation of responsibilities and practical value made a strong impression, so I have continued studying it and applying it consistently in **CreditFlow**. This repository is the result of that ongoing practice: a real-world-inspired project where architectural decisions can be explored, refined, and documented over time.

### 🎯 Purpose

- 🏦 **Domain Foundation:** A solid backend core for credit, amortization, and loan-management workflows.
- 🧱 **Layered Architecture:** A practical exercise in strict separation of concerns and dependency management.
- 🔐 **Enterprise Patterns:** A reference implementation for JWT authentication, EF Core persistence, service composition, and REST API design.
- 🚀 **Continuous Evolution:** An active space for applying clean software engineering practices to a domain with clear financial business rules.

> **Current Capabilities:** User registration, login, current-user lookup, JWT Bearer authentication, health checks, database seeding, structured logging, and the core domain model required to extend the full lending and collection lifecycle.

---

## 🏗️ Architecture

CreditFlow follows a strict **N-Layer Architecture** with explicit boundaries and unidirectional dependencies:

```text
┌─────────────────────────────────────────────────────────────────────────┐
│  🌐 CreditFlow (ASP.NET Core Web API)                                   │
│     Controllers • Middleware • JWT Auth • Swagger • Startup             │
└────────────────────────────────────┬────────────────────────────────────┘
                                     │ depends on
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│  ⚙️ CreditFlow.Service (BussinesLogic)                                  │
│     Application Services • DTOs • AutoMapper Profiles • Business Rules  │
└────────────────────────────────────┬────────────────────────────────────┘
                                     │ depends on
                                     ▼
┌─────────────────────────────────────────────────────────────────────────┐
│  🗄️ CreditFlow.DataAccess                                               │
│     EF Core DbContext • Repositories • Fluent API Configs • Seeding     │
└────────────────────────────────────┬────────────────────────────────────┘
                                     │ depends on
                 ┌───────────────────┴───────────────────┐
                 ▼                                       ▼
┌─────────────────────────────────┐     ┌─────────────────────────────────┐
│  📦 CreditFLow.Domain           │     │  🧰 CreditFlow.Common           │
│     Entities • Domain Contracts │     │     Results • Errors • Paging   │
└─────────────────────────────────┘     └─────────────────────────────────┘
