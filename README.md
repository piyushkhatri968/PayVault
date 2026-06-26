# PayVault — Digital Wallet & Payment API

A full-stack digital wallet application where users register, hold balances, and transfer money between accounts. Every movement is recorded in a **double-entry ledger** so balances always reconcile, transfers are **atomic**, and concurrent operations are protected by **optimistic concurrency control**.

Built as a portfolio project to demonstrate clean backend architecture, secure authentication, and correct handling of money.

## Tech Stack

- **Backend:** ASP.NET Core 8 Web API, C#
- **Database:** SQL Server, Entity Framework Core 8 (code-first migrations)
- **Auth:** JWT bearer tokens, BCrypt password hashing
- **Frontend:** Angular 19 (standalone components, reactive forms)
- **Architecture:** Clean Architecture (Domain / Application / Infrastructure / Api)

## Key Features

- **Authentication** — register & login with salted BCrypt password hashes and signed JWT tokens.
- **Accounts** — each user owns one or more balance-holding accounts, scoped to their identity (no user can access another's accounts).
- **Transfers** — money moves between accounts as an **atomic database transaction**: both balance updates and both ledger entries commit together, or roll back entirely.
- **Double-entry ledger** — every transfer writes two ledger entries (a debit and a credit) sharing one transaction id and summing to zero, so total money in the system is always conserved.
- **Optimistic concurrency** — accounts carry a `RowVersion` token; concurrent transfers that would cause a lost update are detected and retried.
- **Consistent error handling** — business-rule violations are thrown as domain exceptions and translated to RFC 7807 `ProblemDetails` responses by a global exception handler.

## Architecture

The solution follows Clean Architecture with dependencies pointing inward:

\`\`\`
PayVault.Domain          → entities & domain exceptions (no dependencies)
PayVault.Application     → DTOs, service interfaces (depends on Domain)
PayVault.Infrastructure  → EF Core DbContext, services, JWT, hashing (depends on Application)
PayVault.Api             → controllers, middleware, startup (depends on Infrastructure + Application)
PayVault-Client          → Angular SPA
\`\`\`

The domain stays persistence-ignorant — all EF Core mapping lives in the Infrastructure layer via the Fluent API.

## Getting Started

### Prerequisites
- .NET SDK 8
- SQL Server (LocalDB / Express / full)
- Node.js 18+ and Angular CLI

### Backend
\`\`\`bash
# from the solution root
dotnet ef database update --project .\PayVault.Infrastructure --startup-project .\PayVault.Api
dotnet run --project .\PayVault.Api --launch-profile http
# API runs on http://localhost:5054 (Swagger at /swagger)
\`\`\`

### Frontend
\`\`\`bash
cd PayVault-Client
npm install
ng serve
# app runs on http://localhost:4200
\`\`\`

> **Note on configuration:** `appsettings.json` contains development placeholder values (a sample JWT signing key and a Windows-authentication connection string). In production these would be supplied via .NET user-secrets, environment variables, or a secrets vault rather than committed to source control.

## What I Learned

- Designing a financial system around a double-entry ledger and why balances are derived, not just stored.
- Guaranteeing correctness with database transactions (atomicity) and optimistic concurrency (preventing lost updates).
- Implementing JWT authentication and authorization from the ground up, including password hashing and token validation.
- Applying Clean Architecture and dependency inversion so business logic stays independent of frameworks and databases.
- Connecting an Angular SPA to a secured API with an HTTP interceptor, route guards, and reactive forms.

---

*Built by Piyush — piyushkhatri968@gmail.com*
