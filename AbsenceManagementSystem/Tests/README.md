# AbsenceManagementSystem — NUnit tests

Standalone test project for the exact AbsenceManagementSystem archive dated 8 December 2026.

## 1. Integration (Rider / terminal)

Extract the ZIP into the folder containing `AbsenceManagementSystem.sln` and `AbsenceManagementSystem.csproj`. Keep the `Tests` folder as shown:

```text
AbsenceManagementSystem/
├── AbsenceManagementSystem.sln
├── AbsenceManagementSystem.csproj
├── Services/
├── Controllers/
└── Tests/
    ├── AbsenceManagementSystem.Tests.csproj
    ├── Services/
    ├── Controllers/
    ├── Common/
    ├── Infrastructure/
    └── CoverageEvidence/
```

From the application root, run once:

```bash
dotnet sln AbsenceManagementSystem.sln add Tests/AbsenceManagementSystem.Tests.csproj
dotnet restore Tests/AbsenceManagementSystem.Tests.csproj
dotnet test Tests/AbsenceManagementSystem.Tests.csproj
```

Alternatively, in JetBrains Rider, right-click the solution and choose **Add > Existing Project**, selecting `Tests/AbsenceManagementSystem.Tests.csproj`. Run tests through the Unit Tests window. If the project already exists in the solution, skip the add step. The supplied application's existing `DefaultItemExcludes` already excludes `Tests/**` from the web project's compilation.

## 2. Measure and enforce service coverage

From the application root, run this command (one line; compatible with Bash/Zsh and PowerShell):

```bash
dotnet test Tests/AbsenceManagementSystem.Tests.csproj /p:CollectCoverage=true '/p:Include=[AbsenceManagementSystem]AbsenceManagementSystem.Services.*' /p:Threshold=65 /p:ThresholdType=line /p:ThresholdStat=total /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./TestResults/coverage/
```

This collects coverage exclusively from business services in the application assembly. Coverlet fails the command if total service line coverage is below 65%. The generated report is stored at `Tests/TestResults/coverage/coverage.cobertura.xml`.

To also capture structured test results, add `--logger "trx;LogFileName=TestResults.trx"` to the command. Rider can also run the normal tests without Coverlet enabled.

## 3. Verification — 8 December 2026

Verified with .NET SDK **6.0.100**, Microsoft.NETCore.App **6.0.0**, Microsoft.AspNetCore.App **6.0.0** and EF Core **6.0.0**.

| Metric | Verified result |
|---|---:|
| Total NUnit test cases | 173 |
| Passed | 173 |
| Failed | 0 |
| Skipped | 0 |
| Service line coverage | 100% |
| Service branch coverage | 97.56% |
| Service method coverage | 100% |
| SoftUni service coverage minimum | 65% |

The raw Coverlet XML report and NUnit/VSTest TRX report from the successful run are in `CoverageEvidence/`.

## 4. Test scope

- **GroupService:** CRUD, ordering, navigation properties, trimming, duplicates, invalid age/name, and missing records.
- **ChildService:** CRUD, group filtering, ordered lists, related absences, select-list creation, and record validation.
- **TeacherService:** CRUD, filtering, ordering, group navigation, and validation.
- **AbsenceService:** CRUD, filtering by date/child/group, date normalization, notes, duplicate absence prevention, valid enum values and missing records.
- **UserAdministrationService:** role precedence, account lookup, role changes, self-role protection, invalid roles, base User role, security stamp updates and Identity error propagation.
- **Controllers:** direct action tests for Group, Child, Teacher, Absence, Home and Admin/Users, including result types, invalid model/route IDs, search, persistence and errors.
- **Common:** validation, data annotations, pagination and search.
- **Security:** expected authorization policies and antiforgery attributes on POST actions. These are metadata inspections, not HTTP middleware integration tests.
- **SQL Server:** schema DDL generation using the actual EF Core SQL Server provider, checking named check constraints, unique indexes and foreign keys without connecting to a server.

## 5. Database and framework compatibility

The web project remains on SQL Server and EF Core 6.0.0. No application source, production dependencies, connection strings, migrations, target framework, or database records are changed.

Tests that execute service queries use the EF Core InMemory provider **6.0.0**, with a fresh database and deterministic test records for each case. Identity uses its real EF Core user store; one controllable failure tests error handling. The InMemory transaction warning is suppressed specifically to exercise the role-change logic, not to claim transaction semantics.

The SQL Server provider tests generate schema SQL without connecting to an instance. InMemory cannot prove SQL Server query translation, real database constraint enforcement, or transaction rollback; these require separate integration tests against a dedicated MSSQL database. The reported coverage measures execution of application service code, not SQL Server engine behaviour.

## 6. Packages

All Microsoft EF Core references remain on 6.0.0. The test project adds NUnit 3.13.3, NUnit3TestAdapter 4.3.1, Microsoft.NET.Test.Sdk 17.3.3 and coverlet.msbuild 3.2.0, which are test tooling versions rather than changes to the .NET runtime.

## 7. Summary for main project README

> The application includes a separate NUnit test project targeting .NET 6.0. It uses isolated EF Core 6.0.0 InMemory databases to exercise business rules and CRUD operations, with additional controller, validation, pagination, authorization metadata and SQL Server schema tests. The verified test run passed all 173 test cases. Coverlet measured 100% line coverage, 97.56% branch coverage and 100% method coverage across the five business services, exceeding the required 65% service coverage threshold. SQL Server remains the production database provider.
