# RRHH Vacation Management

A full-stack vacation request management application developed with ASP.NET Core MVC, .NET 10, Entity Framework Core, and SQL Server.

The system allows employees to request vacation days and managers to approve or reject requests.

## Technologies

- .NET 10
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- JWT Bearer Authentication
- Razor Views
- JavaScript
- Bootstrap
- Swagger / OpenAPI

## Features

### Employees

- Authenticate using email and password.
- View available vacation days.
- Submit vacation requests.
- Preview requested business days.
- View vacation request history.
- Cancel pending requests.

### Managers

- Authenticate using JWT.
- View pending requests from all employees.
- Approve vacation requests.
- Reject vacation requests.

### Business Rules

- Vacation days exclude Saturdays and Sundays.
- National holidays are not considered.
- Vacation requests cannot start in the past.
- Employees cannot request more days than their available balance.
- Vacation days are deducted only when a request is approved.
- Requests can only be approved or rejected while pending.
- Employees cannot cancel requests belonging to other employees.
- Optimistic concurrency control is implemented using SQL Server `rowversion`.

## Architecture

The application follows a layered architecture:

Controller → Service → Repository → Database

### Controllers

Handle HTTP requests, input validation, authorization, and HTTP responses.

### Services

Implement business rules, including vacation calculations, balance validation, approval, and rejection.

### Repositories

Encapsulate database access using Entity Framework Core.

### Database

SQL Server stores employees and vacation requests.

Entity Framework Core migrations are used to create and update the database schema.

## Database Schema

### Employees

- Id
- Name
- Email (unique)
- PasswordHash
- Role
- AvailableVacationDays (default: 12)
- CreatedAt
- RowVersion

### VacationRequests

- Id
- EmployeeId
- StartDate
- EndDate
- BusinessDays
- Reason
- Status
- ManagerId (nullable)
- ManagedAt (nullable)
- CreatedAt
- RowVersion

### Relationships

- One employee can create multiple vacation requests.
- One manager can process multiple vacation requests.
- Both relationships reference the Employees table.

### Indexes

A unique index is configured on `Employees.Email`.

This prevents duplicate employee accounts and improves email-based lookups during authentication.

An additional index is configured on `VacationRequests.Status` to improve queries filtering requests by status.

## Requirements

Before running the application, install:

- .NET 10 SDK
- SQL Server
- Visual Studio 2026 or another compatible development environment

## Local Setup

### 1. Clone the repository

```bash
git clone https://github.com/chiflis/RRHHVacationManagement.git
cd RRHHVacationManagement
```

### 2. Configure SQL Server

Update the connection string in `appsettings.json` or use environment-specific configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=RRHHVacationManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

The example uses Windows Authentication.

### 3. Configure JWT

The application requires:

- `Jwt:Key`
- `Jwt:Issuer`
- `Jwt:Audience`

Example non-secret settings:

```json
{
  "Jwt": {
    "Issuer": "RRHHVacationManagement",
    "Audience": "RRHHVacationManagementUsers",
    "ExpirationMinutes": 60
  }
}
```

The signing key must not be committed to Git.

For local development, configure .NET User Secrets:

```bash
dotnet user-secrets set "Jwt:Key" "<YOUR_SECURE_RANDOM_KEY>"
```

Use a cryptographically random signing key of at least 32 bytes.

### 4. Create the database

Open Visual Studio's Package Manager Console.

Execute:

```powershell
Update-Database
```

Entity Framework Core will create the database and apply the migrations.

Alternatively, use:

```bash
dotnet ef database update
```

If using the CLI, ensure the `dotnet-ef` tool is installed.

### 5. Run the application

```bash
dotnet run
```

Open the HTTPS URL displayed in the console and navigate to:

```text
/login
```

## Creating a Manager Account

Public registration always creates accounts with the `Employee` role.

For local testing:

1. Register a new employee through `POST /auth/register`.
2. Open SQL Server Management Studio.
3. Execute:

```sql
USE RRHHVacationManagementDb;

UPDATE Employees
SET Role = 'Manager'
WHERE Email = 'manager@example.com'
  AND Role = 'Employee';
```

Replace the email with the registered test account.

4. Log in again to generate a JWT containing the Manager role.

This manual role assignment is intended only for local testing.

## API Endpoints

### Authentication

| Method | Endpoint | Access |
|---|---|---|
| POST | `/auth/register` | Public |
| POST | `/auth/login` | Public |

### Employee Endpoints

| Method | Endpoint | Access |
|---|---|---|
| GET | `/vacation-requests/balance` | Employee |
| POST | `/vacation-requests` | Employee |
| GET | `/vacation-requests` | Employee |
| DELETE | `/vacation-requests/{id}` | Employee |

The GET endpoint supports optional filtering:

```text
/vacation-requests?status=Pending
```

### Manager Endpoints

| Method | Endpoint | Access |
|---|---|---|
| GET | `/vacation-requests/pending` | Manager |
| PUT | `/vacation-requests/{id}/approve` | Manager |
| PUT | `/vacation-requests/{id}/reject` | Manager |

Protected endpoints require:

```http
Authorization: Bearer <JWT_TOKEN>
```

## Swagger

Swagger UI is available in the Development environment:

```text
/swagger
```

The interface provides interactive API documentation.

## HTTP Status Codes

- `200 OK`: Successful retrieval or login.
- `201 Created`: Resource created successfully.
- `204 No Content`: Successful cancellation, approval, or rejection.
- `400 Bad Request`: Invalid input or dates.
- `401 Unauthorized`: Missing or invalid authentication.
- `403 Forbidden`: Insufficient permissions.
- `404 Not Found`: Resource not found or inaccessible.
- `409 Conflict`: Invalid request state or insufficient balance.

## Security

- Passwords are stored using ASP.NET Core Identity password hashing.
- JWT tokens contain employee identification and role claims.
- Role-based authorization protects API endpoints.
- JWT signing keys are stored outside source control.
- The frontend uses sessionStorage for JWT persistence during the browser session.

## Design Decisions and Limitations

- Razor Views and JavaScript were selected to keep the frontend lightweight.
- The application uses a single MVC project containing both the frontend and REST API.
- Vacation calculations exclude weekends but not national holidays.
- Pending vacation requests are physically deleted when cancelled.
- JWT refresh tokens are not implemented.
- Logout clears the browser session but does not revoke previously issued JWTs.
- JWTs stored in sessionStorage remain accessible to JavaScript, so a production implementation should consider stronger token-handling mechanisms.
- SQL Server rowversion is used for optimistic concurrency control.
- The project prioritizes required functionality and clear separation of responsibilities over advanced UI design.

## Development Workflow

Development tasks were tracked using GitHub Issues.

Feature branches and intermediate commits were used to maintain traceability between requirements and implementation.

## Future Improvements

- Automated unit and integration tests.
- National holiday calendars.
- Pagination.
- Vacation balance reports.
- More advanced user and role administration.
- Enhanced authentication and session management.