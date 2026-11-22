# NewsPortal Backend

The backend API for **NewsPortal**, a full-stack news platform built with **ASP.NET Core Web API and .NET 9**.

This project follows a layered architecture and provides authentication, authorization, news management, content moderation, database persistence, and other services required by the NewsPortal frontend.

## Project Overview

NewsPortal provides backend services for:

- User authentication and authorization
- News creation, editing, and publication workflow
- Categories, cities, and tags
- Multiple images for news articles
- Comments and moderation
- Reactions and bookmarks
- Notifications
- Newsletter subscriptions
- Email verification and password reset
- Popular, featured, and related news
- SEO-friendly news slugs
- Request validation and error handling
- Logging and API security features

The API communicates with the React frontend through RESTful endpoints.

## Tech Stack

### Backend
- C#
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- LINQ
- RESTful APIs
- Dependency Injection
- JWT Authentication & Authorization
- FluentValidation

### Database
- SQL Server
- Entity Framework Core
- EF Core Migrations

### Architecture & Design Patterns
- Layered Architecture
- Repository Pattern
- Unit of Work
- DTOs
- Service Layer
- SOLID Principles

### Development & Infrastructure
- Swagger / OpenAPI
- Serilog
- Global Exception Handling
- Rate Limiting
- CORS
- Security Headers
- Git & GitHub

## Architecture

The backend follows a layered architecture that separates API responsibilities, application logic, domain models, and infrastructure concerns.

```text
backend/
│
├── NewsPortal.API/
│   ├── Controllers/
│   ├── Middleware/
│   └── Program.cs
│
├── NewsPortal.Application/
│   ├── DTOs/
│   ├── Services/
│   ├── Interfaces/
│   └── Validators/
│
├── NewsPortal.Domain/
│   ├── Entities/
│   └── Enums/
│
├── NewsPortal.Infrastructure/
│   ├── Persistence/
│   ├── Migrations/
│   ├── Repositories/
│   └── Services/
│
├── NewsPortal.Application.Tests/
│   └── Services/
│
└── NewsPortal.slnx
```

### Layer Responsibilities

- **API:** HTTP endpoints, controllers, middleware, authentication configuration, and application startup.
- **Application:** Business logic, services, DTOs, interfaces, validation, and application workflows.
- **Domain:** Core entities, enums, and domain models.
- **Infrastructure:** Database access, Entity Framework Core, repositories, migrations, and infrastructure implementations.
- **Application.Tests:** Unit tests for application services.

This separation helps keep the codebase maintainable, testable, and easier to extend.

## Authentication & Authorization

The API uses JWT-based authentication and role-based authorization to secure protected endpoints.

### Authentication
- User registration and login
- JWT access tokens
- Password hashing
- Email verification
- Password reset flow
- Protected API endpoints

### Authorization
- Role-based access control
- User and Admin roles
- Admin-only operations
- Resource ownership checks
- ASP.NET Core authorization attributes

## News Workflow & Publication

NewsPortal implements a publication workflow that allows users to submit news while giving administrators control over the publishing process.

### News Statuses

- **Draft:** News that is still being prepared.
- **PendingReview:** News submitted by a regular user and waiting for administrator review.
- **Published:** News approved and available for public access.

Regular users can submit news for review. Administrators can review submissions, publish approved content, and manage protected resources.

## Database & Entity Framework Core

NewsPortal uses **SQL Server** as its relational database and **Entity Framework Core** for data access and database management.

### Database Features
- Code-first approach
- EF Core migrations
- Entity relationships and configurations
- LINQ-based data queries
- Repository-based data access
- Unit of Work pattern

The Infrastructure layer contains the database context, migrations, repositories, and persistence implementations.

### Main Data Areas
- Users and roles
- News articles
- Categories and cities
- Tags
- News images
- Comments
- Reactions
- Bookmarks
- Notifications
- Newsletter subscriptions
- Email verification and password reset workflows

## API Documentation & Swagger

Swagger / OpenAPI is integrated into the project to provide interactive API documentation and make endpoint testing easier during development.

The API includes endpoints for authentication, news management, categories, cities, tags, comments, reactions, bookmarks, notifications, newsletter subscriptions, and profile management.

## Error Handling, Validation & Logging

The backend includes centralized mechanisms for validation, error handling, and application logging.

### Validation
- FluentValidation for request validation
- Validation of user input and API requests
- Business rule validation in the application layer

### Error Handling
- Global exception handling middleware
- Consistent API error responses
- Centralized handling of unexpected application errors

### Logging
- Serilog for structured application logging
- Logging of important application events and errors

## Security & API Protection

The API includes several security mechanisms:

- JWT-based authentication
- Role-based authorization
- Protected API endpoints
- Resource ownership checks
- Rate limiting
- CORS configuration
- Security headers
- Validation of incoming API requests

Sensitive configuration values must be provided through User Secrets or environment variables and must not be committed to source control.

## Getting Started

### Prerequisites

Make sure the following tools are installed:

- .NET 9 SDK
- SQL Server or SQL Server LocalDB
- Entity Framework Core CLI (EF Core 9)
- Git

### Clone the Repository

The backend is part of the NewsPortal monorepo.

```bash
git clone https://github.com/AliFani1382/NewsPortal.git
cd NewsPortal/backend
```

### Configure Application Settings

Before running the API, configure the required application settings:

- Database connection string
- JWT authentication key and settings
- CORS configuration
- SMTP settings, if email functionality is required
- File upload settings
- Logging configuration

Use .NET User Secrets for local development or environment variables for deployment.

For example, from the `backend` directory:

```bash
dotnet user-secrets init --project NewsPortal.API/NewsPortal.API.csproj
```

Set the required values using your own configuration:

```bash
dotnet user-secrets set "ConnectionStrings:sqlconnection" "YOUR_CONNECTION_STRING" --project NewsPortal.API/NewsPortal.API.csproj

dotnet user-secrets set "Jwt:Key" "YOUR_LONG_RANDOM_SECRET" --project NewsPortal.API/NewsPortal.API.csproj
```

Do not use the example placeholder values as real credentials.

### Restore Dependencies

```bash
dotnet restore NewsPortal.slnx
```

### Apply Database Migrations

Migrations are located in the `NewsPortal.Infrastructure` project, while the API project is used as the startup project.

```bash
dotnet ef database update --project NewsPortal.Infrastructure/NewsPortal.Infrastructure.csproj --startup-project NewsPortal.API/NewsPortal.API.csproj
```

### Build the Backend

```bash
dotnet build NewsPortal.slnx
```

### Run the API

```bash
dotnet run --project NewsPortal.API/NewsPortal.API.csproj
```

Once the API is running, use Swagger to explore and test the available endpoints.

## Unit Testing

The backend includes a dedicated test project:

`NewsPortal.Application.Tests`

The tests are written using:

- xUnit
- Moq
- Microsoft.NET.Test.Sdk

The current test suite covers application services, including NewsService functionality.

Run all backend tests from the `backend` directory:

```bash
dotnet test NewsPortal.slnx
```

## Project Structure & Key Components

### NewsPortal.API
Contains the HTTP API layer, including controllers, middleware, API configuration, and authentication setup.

### NewsPortal.Application
Contains application services, DTOs, interfaces, validators, and business workflows.

### NewsPortal.Domain
Contains the core entities, enums, and domain models.

### NewsPortal.Infrastructure
Contains Entity Framework Core, database context and configurations, migrations, repositories, and infrastructure services.

### NewsPortal.Application.Tests
Contains unit tests for application services and their business logic.

## Related Documentation

- [Frontend Documentation](../frontend/README.md)
- [Main Repository](https://github.com/AliFani1382/NewsPortal)
- [GitHub Profile](https://github.com/AliFani1382)

## Project Status

NewsPortal is a practical full-stack portfolio project developed with a focus on:

- Maintainable backend architecture
- Authentication and authorization
- Database management with Entity Framework Core
- Real-world business workflows
- Unit testing
- API validation and error handling
- Security and application logging
- RESTful API design

The backend is maintained alongside the React frontend in a single monorepository.

---

Built with **ASP.NET Core, .NET 9, Entity Framework Core, and SQL Server**.