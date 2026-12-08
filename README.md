# Absence Management System

A web-based kindergarten management application for organising groups, children, teachers and daily absence records.

![.NET](https://img.shields.io/badge/.NET-6.0-512BD4)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-6.0.0-512BD4)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927)
![NUnit](https://img.shields.io/badge/Tests-NUnit-25A162)

Developed as an individual project for the **ASP.NET Advanced course at SoftUni**.

## Table of Contents

- [Project Overview](#project-overview)
- [Features](#features)
- [User Roles and Permissions](#user-roles-and-permissions)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Database Design](#database-design)
- [Validation and Security](#validation-and-security)
- [Getting Started](#getting-started)
- [Using the Application](#using-the-application)
- [Testing and Code Coverage](#testing-and-code-coverage)
- [Troubleshooting](#troubleshooting)
- [Design Decisions and Limitations](#design-decisions-and-limitations)

## Project Overview

Absence Management System is designed to simplify the daily administrative work of kindergarten staff. Instead of maintaining separate attendance notes and disconnected records, teachers and directors can manage kindergarten information through one centralised web application.

The application enables authorised staff to locate children, review their group and absence history, maintain teacher assignments and record absences by date and reason. An administrator controls staff permissions through a dedicated administration area.

The main objectives are to reduce manual record keeping, maintain consistent data, prevent unauthorised access and provide a clear, responsive interface for everyday use.

## Features

### Group Management

- Browse kindergarten groups and search by group name.
- View the group's age category, assigned teachers, enrolled children and absence counts.
- Create, update and delete groups (management permissions required).
- Display overall group, child and teacher counts.
- Prevent duplicate group names and invalid age categories.

### Child Management

- Register children by their first name, last name and assigned group.
- Browse and search children by name or group.
- View an individual child's details and absence records.
- Update a child's information or transfer the child to another group.
- Delete child records using dedicated confirmation views.

### Teacher Management

- Register teachers and assign them to kindergarten groups.
- Browse and search the teacher directory.
- View individual teacher details, edit assignments and delete records.
- Validate that the group associated with each teacher exists.

### Absence Management

- Record absences for individual children.
- Store the absence date, type and an optional note.
- Support three absence types: **Unexcused**, **Excused** and **Medical**.
- Browse, search, edit and delete absence records.
- Filter the absence list for a particular child.
- Provide service-level queries by child, date, and group/date.
- Prevent duplicate absences for the same child on the same calendar day.
- Reject future absence dates and excessively long notes.

### Account and User Administration

- Register, sign in and sign out using ASP.NET Core Identity.
- Assign the standard User role to new accounts.
- Manage user roles from a protected Admin area.
- Prevent administrators from changing their own role through the administration interface.
- Refresh the user's security stamp following a successful role change.

### User Interface

- Responsive Bootstrap-based layout with role-aware navigation.
- Razor views, reusable partial views and shared application layout.
- Search and pagination on the main record and user listings (10 records per page).
- Server-side and client-side form validation.
- Success notifications, delete confirmation pages and custom error/status pages.

## User Roles and Permissions

Access is controlled by ASP.NET Core Identity roles and named authorization policies. New users do not automatically obtain access to kindergarten records.

| Capability | User | Teacher | Director | Administrator |
| --- | :---: | :---: | :---: | :---: |
| Register and sign in | Yes | Yes | Yes | Yes |
| View groups, children and teachers | No | Yes | Yes | Yes |
| View, create, edit and delete absences | No | Yes | Yes | Yes |
| Create, edit and delete groups | No | No | Yes | Yes |
| Create, edit and delete children | No | No | Yes | Yes |
| Create, edit and delete teachers | No | No | Yes | Yes |
| Access the administration area | No | No | No | Yes |
| Assign roles to other accounts | No | No | No | Yes |

The application defines the following authorization policies:

| Policy | Required roles |
| --- | --- |
| `StaffAccess` | Teacher, Director or Administrator |
| `ManagementAccess` | Director or Administrator |
| `AdministratorAccess` | Administrator |

The `Parent` role is also seeded, but it is not currently assignable through the administration interface and does not have a dedicated parent portal or independent record-access policy.

## Technology Stack

| Technology | Purpose |
| --- | --- |
| C# / .NET 6 | Application language and runtime |
| ASP.NET Core MVC 6 | Controllers, routing and web application framework |
| Razor Views and Razor Pages | Server-rendered pages and account management |
| Entity Framework Core 6.0.0 | Object-relational mapping and migrations |
| Microsoft SQL Server | Relational application database |
| ASP.NET Core Identity 6.0.0 | Authentication, accounts and role-based authorization |
| Bootstrap, HTML, CSS and JavaScript | Responsive user interface |
| jQuery Validation / Unobtrusive Validation | Client-side form validation |
| LINQ and asynchronous EF Core queries | Data retrieval and business operations |
| NUnit 3.13.3 | Automated tests |
| EF Core InMemory 6.0.0 | Isolated service test databases |
| Coverlet 3.2.0 | Code coverage measurement |
| JetBrains Rider / Visual Studio | Development environment |

The web project targets `net6.0`. Its Microsoft Entity Framework Core and Identity package references are intentionally pinned to version **6.0.0**.

## Architecture

The application follows the Model–View–Controller architectural pattern with a separate service layer. Responsibilities are organised into logical folders within the web project; the automated tests are a separate project.

```mermaid
flowchart TD
    A["Browser"] --> B["MVC controllers / Identity pages"]
    B --> C["Service interfaces and implementations"]
    C --> D["AbsenceDbContext / Identity stores"]
    D --> E["Microsoft SQL Server"]
    B --> F["Razor views and partials"]
    F --> A
```

- **Presentation layer:** Controllers accept requests, validate input, call services and return views, redirects or HTTP status results. Razor renders the UI.
- **Business logic layer:** Services handle record management, validation, duplicate prevention, queries and role changes. Interfaces make the services easier to substitute and test.
- **Data access layer:** `AbsenceDbContext` manages EF Core entities, relationships and the Identity schema. Migrations maintain the SQL Server database structure.
- **DTOs:** Dedicated input models restrict the properties accepted from forms and provide data-annotation validation.
- **Dependency injection:** Services are registered with scoped lifetimes in `Program.cs` and injected through constructors.

### Project Structure

```text
AbsenceManagementSystem/
├── Areas/
│   ├── Admin/                  # User and role management
│   └── Identity/               # Login, registration and account pages
├── Common/                    # Validation, pagination, errors and role policies
├── Controllers/               # MVC controllers
├── Data/
│   ├── AbsenceDbContext.cs     # EF Core and Identity database context
│   ├── IdentityDbSeeder.cs     # Roles and initial administrator
│   └── Seeder.cs               # Initial sample kindergarten records
├── DTOs/                      # Form and administration models
├── Migrations/                # Database schema history
├── Models/                    # Domain and Identity entities
├── Services/
│   ├── Contracts/             # Service interfaces
│   └── *.cs                   # Business logic implementations
├── Tests/                     # Separate NUnit test project
├── Views/                     # Razor views and shared partials
├── wwwroot/                   # CSS, JavaScript and static libraries
├── Properties/                # Local launch profiles
├── appsettings.json
├── Program.cs
├── AbsenceManagementSystem.csproj
└── AbsenceManagementSystem.sln
```

### Core Application Services

| Service | Responsibility |
| --- | --- |
| `GroupService` | Group CRUD, uniqueness checks, age validation and related records |
| `ChildService` | Child CRUD, group assignments, child details and group selection lists |
| `TeacherService` | Teacher CRUD, group assignment validation and group filtering |
| `AbsenceService` | Absence CRUD, date and group filtering, type checks and duplicate prevention |
| `UserAdministrationService` | User lookups, role precedence, role changes and security stamp updates |

## Database Design

The application contains five main entity models, including its custom Identity user model.

| Entity | Main properties and purpose |
| --- | --- |
| `Group` | Id, Name, AgeGroup; represents a kindergarten group |
| `Child` | Id, FirstName, LastName, GroupId; represents an enrolled child |
| `Teacher` | Id, FirstName, LastName, GroupId; represents a teacher assigned to a group |
| `Absence` | Id, Date, Type, Note, ChildId; represents an individual absence |
| `ApplicationUser` | Inherits IdentityUser; represents an authenticated application account |

```mermaid
erDiagram
    GROUP ||--o{ CHILD : contains
    GROUP ||--o{ TEACHER : has
    CHILD ||--o{ ABSENCE : has
```

Each child and teacher belongs to one group. Each absence belongs to one child.

ASP.NET Core Identity manages accounts, roles, claims, logins and tokens in the same database, using its own relational tables. Identity accounts and teacher records are separate entities; the current schema does not link individual teacher accounts to specific kindergarten groups.

### Data Integrity

The database includes:

- Foreign keys for child/group, teacher/group and absence/child relationships.
- A unique index on group names.
- A unique composite index on `ChildId` and `Date` in the Absences table.
- Check constraints for group age categories (3–6) and absence types (1–3).
- Cascade deletion for the required domain relationships.

The absence service normalises dates to midnight before saving them, allowing the composite index to enforce one absence per child per day.

> **Important:** Deleting a group can also delete its related children, teachers and the children's absences. Deleting a child can delete that child's absence history. Use deletion deliberately and keep backups of important databases.

### Seed Data

At startup, the application applies pending SQL Server migrations. If all four domain tables are empty, the data seeder inserts sample records:

- 4 kindergarten groups (Butterflies, Ladybugs, Rainbows and Sunflowers).
- 8 teachers.
- 16 children.
- 7 absence records.

Identity roles are seeded separately if missing. An initial administrator is created only when both administrator configuration values are provided.

## Validation and Security

### Validation Rules

| Field / operation | Rule |
| --- | --- |
| Group name | Required, 3–20 characters after trimming; must be unique |
| Group age category | Integer between 3 and 6 |
| Child and teacher names | Required, 2–50 characters after trimming |
| Group assignment | Must reference an existing group |
| Absence child | Must reference an existing child |
| Absence date | Required; cannot be in the future; normalised to calendar date |
| Absence type | Must be a defined AbsenceType enum value |
| Absence note | Optional, maximum 250 characters |
| Absence uniqueness | One record per child per date |
| Account email | Valid and unique email address |
| Account password | At least 8 characters, uppercase, lowercase, digit and special character |

Validation is implemented using DTO data annotations, controller model-state checks, service-level rules and database constraints. Relational constraints provide additional protection where application-level validation alone would not be sufficient.

### Security Measures

- ASP.NET Core Identity password hashing rather than storing plaintext passwords.
- Role-based authorization policies and an authenticated-user fallback policy.
- HTTPS redirection, production-mode HSTS and secure HTTP-only authentication cookies.
- Account lockout after five failed sign-in attempts for five minutes.
- Eight-hour cookie expiration with sliding renewal and security stamp validation.
- Anti-forgery validation on unsafe MVC requests and explicit POST-action anti-forgery attributes.
- Route ID and submitted model ID checks to prevent simple parameter tampering.
- EF Core LINQ queries for ordinary data access instead of manually concatenated SQL.
- Razor's default HTML encoding for displayed user input.
- Custom exception and HTTP status handling.
- User Secrets or environment variables for sensitive local configuration.

## Getting Started

Follow these instructions to run the application locally.

### 1. Prerequisites

Install or have access to:

- .NET 6 SDK (the project was verified with SDK 6.0.100 and runtime 6.0.0).
- Microsoft SQL Server, either on your machine, on a reachable server, or in a compatible Docker container.
- JetBrains Rider or Visual Studio 2022 (optional when using the terminal).
- Git, if cloning from a Git repository.
- Docker Desktop, only if using the Docker-based database option.

Verify your installed .NET SDK and runtimes:

```bash
dotnet --list-sdks
dotnet --list-runtimes
```

The application requires the .NET 6 and ASP.NET Core 6 runtimes. Do not change the target framework or EF Core package versions when following this guide.

### 2. Obtain the Source Code

Download and extract the project archive, or clone the GitHub repository:

```bash
git clone https://github.com/ivanPeshterskii/AbsenceManagementSystem.git
cd AbsenceManagementSystem
```
 If you downloaded the archive, navigate to the extracted folder instead.

All commands below must be executed from the directory containing both `AbsenceManagementSystem.sln` and `AbsenceManagementSystem.csproj`.

### 3. Start SQL Server

#### Option A — Existing SQL Server

Use a reachable SQL Server instance with SQL authentication or Windows integrated authentication. Ensure the server is started, its port is reachable and your account has permission to create the development database (or use an existing database with permission to apply migrations).

The examples below use a dedicated development database named `AbsenceManagementSystemDb`.

#### Option B — SQL Server in Docker

If you do not have a SQL Server instance, you can use a SQL Server 2022 development container on a compatible host.

On macOS/Linux (Bash or Zsh), choose a strong password and store it in an environment variable for the current terminal:

```bash
read -s MSSQL_SA_PASSWORD
export MSSQL_SA_PASSWORD
```

Enter the password when prompted by `read` (input is hidden). Use at least 8 characters, including upper- and lower-case letters, digits and a special character.

Run the container:

```bash
docker run -d --name absence-sqlserver \
  -e ACCEPT_EULA=Y \
  -e MSSQL_PID=Developer \
  -e "MSSQL_SA_PASSWORD=$MSSQL_SA_PASSWORD" \
  -p 127.0.0.1:1433:1433 \
  -v absence-sql-data:/var/opt/mssql \
  mcr.microsoft.com/mssql/server:2022-latest
```

Check its status and wait until SQL Server is ready to accept connections:

```bash
docker ps
docker logs absence-sqlserver
```

The named volume preserves database files between container restarts. To restart an existing container, run:

```bash
docker start absence-sqlserver
```

> SQL Server Linux container images target x86-64. On Apple Silicon Macs, a compatible remote or x86-64 SQL Server host is the recommended alternative if the container cannot run reliably. The Docker command is an optional setup example, not a required part of the application.

### 4. Configure the Database Connection

The application reads `ConnectionStrings:DefaultConnection`. For local development, use .NET User Secrets so credentials are not committed to Git. The project already contains a UserSecretsId, so there is no need to initialise a new one.

For SQL Server running locally with SQL authentication:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=AbsenceManagementSystemDb;User Id=sa;Password=YOUR_SQL_PASSWORD;TrustServerCertificate=True;"
```

Replace `YOUR_SQL_PASSWORD` with your SQL Server password. If you followed the Docker instructions in Bash/Zsh, you can instead use the environment variable:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=AbsenceManagementSystemDb;User Id=sa;Password=$MSSQL_SA_PASSWORD;TrustServerCertificate=True;"
unset MSSQL_SA_PASSWORD
```

For an existing Windows SQL Server instance using integrated authentication, an alternative example is:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=AbsenceManagementSystemDb;Integrated Security=True;TrustServerCertificate=True;"
```

Adjust the host, instance, port, database name and authentication method to match your installation.

For environments where User Secrets are not available, supply the equivalent environment variable:

```text
ConnectionStrings__DefaultConnection
```

`TrustServerCertificate=True` is used here for local development only. Production configurations should use an appropriately trusted server certificate and credentials with limited permissions.

### 5. Configure the Initial Administrator

Configure both settings before the first successful application startup if you want an initial administrative account:

```bash
dotnet user-secrets set "SeedAdministrator:Email" "admin@example.com"
dotnet user-secrets set "SeedAdministrator:Password" "YOUR_STRONG_ADMIN_PASSWORD"
```

Replace the example email with your intended administrator email address and the password with a strong password that meets the application's password policy.

Alternatively, configure the environment variables `SeedAdministrator__Email` and `SeedAdministrator__Password`.

The application will create the account with both User and Administrator roles. If neither value is configured, account seeding is skipped. If only one is configured, startup fails. If the email is already registered as a non-administrator, startup also fails to prevent unintended privilege escalation.

Do not publish administrator credentials, SQL passwords or the contents of your local secrets file.

### 6. Restore and Build the Project

```bash
dotnet restore AbsenceManagementSystem.csproj
dotnet build AbsenceManagementSystem.csproj
```

### 7. Database Migrations

The application automatically executes pending migrations during startup through `DbSeeder.SeedAsync`. For a fresh database, manually running migrations is therefore optional.

To apply the migrations explicitly, install the matching EF Core CLI tool if it is not already available:

```bash
dotnet tool install --global dotnet-ef --version 6.0.0
```

If a global tool is already installed with another version and you do not want to change it, skip manual migration and use the built-in startup migration instead.

Run the following commands only with a configured connection string pointing to the intended development database. On Bash/Zsh:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet ef database update --project AbsenceManagementSystem.csproj --startup-project AbsenceManagementSystem.csproj
```

On PowerShell, set the environment first:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project AbsenceManagementSystem.csproj --startup-project AbsenceManagementSystem.csproj
```

> **Existing database:** Back up your database before applying migrations. The record-constraint migration rejects duplicate child/day absences and normalises existing absence dates. Resolve inconsistent or duplicate records before applying it; do not delete the database simply to bypass a migration failure.

### 8. Run the Application

On Windows and macOS, trust the local development HTTPS certificate if needed:

```bash
dotnet dev-certs https --trust
```

On Linux, use the appropriate local certificate trust procedure for your distribution and browser.

Start the project with the supplied launch profile:

```bash
dotnet run --project AbsenceManagementSystem.csproj --launch-profile AbsenceManagementSystem
```

Open the browser at:

- **HTTPS:** https://localhost:7130
- HTTP (redirects to HTTPS): http://localhost:5008

Use the HTTPS address, since the authentication cookie is configured as secure. The launch profile sets the environment to Development, enabling the configured User Secrets. The terminal output will show the active listening addresses.

#### Running in JetBrains Rider

1. Open `AbsenceManagementSystem.sln` in Rider.
2. Ensure the selected SDK supports .NET 6.
3. Restore the NuGet packages.
4. Configure the database connection and administrator secrets using the terminal.
5. Select the `AbsenceManagementSystem` launch profile and click **Run**.
6. Open the HTTPS address shown in the Run window.

## Using the Application

After starting the application:

1. Sign in with the administrator email and password configured in the previous steps.
2. Open **Administration** to review registered accounts and assign permissions to other users.
3. To create a staff account, register a new user using the registration page, sign in as the administrator and assign the account the Teacher or Director role.
4. Open **Groups**, **Children** or **Teachers** to browse the sample data. Directors and administrators can maintain the records.
5. Open **Absences**, select a child, choose the date and type, optionally enter a note and save the absence.
6. Use the search and pagination controls to locate records. Open a child's details to review their absence history.

| Page | Local route |
| --- | --- |
| Home | `/` |
| Register | `/Identity/Account/Register` |
| Login | `/Identity/Account/Login` |
| Groups | `/Groups` |
| Children | `/Children` |
| Teachers | `/Teacher` |
| Absences | `/Absences` |
| Administration | `/Admin/Users` |

Public visitors can access the home, registration and login pages. Registered users without staff permissions see a message asking them to contact an administrator for access.

## Testing and Code Coverage

A separate NUnit project covers the five business services as well as MVC actions, validation, DTOs, pagination, authorization metadata and SQL Server schema generation.

### Add the Test Project

If the `Tests` folder was supplied separately, extract it into the application root. If it has not yet been added to the solution, run:

```bash
dotnet sln AbsenceManagementSystem.sln add Tests/AbsenceManagementSystem.Tests.csproj
```

No change to the web project is necessary: the existing web project already excludes the `Tests/**` directory from its default items.

### Run Tests

```bash
dotnet restore Tests/AbsenceManagementSystem.Tests.csproj
dotnet test Tests/AbsenceManagementSystem.Tests.csproj
```

Tests can also be run using Rider's Unit Tests window.

### Measure Business Service Coverage

Run this command from the application root (Bash/Zsh or PowerShell):

```bash
dotnet test Tests/AbsenceManagementSystem.Tests.csproj /p:CollectCoverage=true '/p:Include=[AbsenceManagementSystem]AbsenceManagementSystem.Services.*' /p:Threshold=65 /p:ThresholdType=line /p:ThresholdStat=total /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./TestResults/coverage/
```

The command measures service code in the application assembly and fails if total service line coverage falls below 65%. The report is generated at `Tests/TestResults/coverage/coverage.cobertura.xml`.

### Verified Results

The test suite was successfully executed against the project snapshot of 8 December 2026, using .NET runtime 6.0.0 and EF Core 6.0.0.

| Metric | Result |
| --- | ---: |
| Total test cases | 173 |
| Passed | 173 |
| Failed | 0 |
| Skipped | 0 |
| Business service line coverage | 100% |
| Business service branch coverage | 97.56% |
| Business service method coverage | 100% |
| Required service line coverage | 65% |

| Business service | Line coverage |
| --- | ---: |
| AbsenceService | 100% |
| ChildService | 100% |
| GroupService | 100% |
| TeacherService | 100% |
| UserAdministrationService | 100% |

The original test results and coverage evidence are included in `Tests/CoverageEvidence/` with the test archive.

Service tests use isolated EF Core InMemory databases so they do not access or modify the application's SQL Server database. SQL Server schema tests use the actual SQL Server provider to generate and inspect DDL without connecting to a live server. These tests demonstrate service code coverage and schema metadata, not end-to-end SQL Server transaction, constraint enforcement or HTTP middleware behaviour.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| .NET runtime or framework not found | Run `dotnet --list-sdks` and `dotnet --list-runtimes`. Ensure .NET 6 and ASP.NET Core 6 are installed and Rider uses a compatible SDK. |
| SQL Server connection refused | Check that SQL Server or the Docker container is running, the host/port are correct and the firewall permits access. |
| Login failed for SQL Server | Check the SQL authentication mode, credentials and the selected instance. |
| DefaultConnection is missing or incorrect | Check the configuration key `ConnectionStrings:DefaultConnection`, the Development environment and your User Secrets. |
| Administrator is not created | Configure both `SeedAdministrator:Email` and `SeedAdministrator:Password`, confirm the password meets the policy, and check that the email is not already registered as a standard user. |
| Access Denied after registration | This is expected for newly registered users until an administrator assigns a staff role. |
| Login does not persist | Open the HTTPS endpoint, not only the HTTP endpoint, and check the local certificate. |
| Migration reports duplicate records | Back up the database and resolve duplicate child/day absences, group names or other invalid data before rerunning migration. |
| Test project not visible in Rider | Confirm the Tests directory is present and add its .csproj to the solution. |
| No coverage report generated | Run the Coverlet command above rather than a plain `dotnet test`. |

## Design Decisions and Limitations

- **Separation of concerns:** Controllers coordinate web requests; services own business logic; EF Core handles persistence.
- **Role-based access:** The application deliberately separates ordinary accounts, staff, management and administrative actions.
- **Centralised validation:** Important rules are repeated at complementary layers to protect both the user interface and the data.
- **Simple deployment:** Application and Identity use a single SQL Server database; startup applies migrations and seeds sample data.
- **Test isolation:** Dedicated test data avoids dependencies on the real database and makes service tests repeatable.
- **Current scope:** The application is intended for kindergarten staff record management. It does not yet implement a dedicated parent portal, teacher-to-user ownership mapping, per-group account restrictions, or full live-database and HTTP integration tests.
- **Development configuration:** Email confirmation is disabled in the supplied development-oriented Identity configuration. Before production deployment, configure an appropriate email service, account confirmation, restricted database credentials, backups and environment-specific secret management.

---

**Absence Management System** — ASP.NET Advanced, SoftUni.
