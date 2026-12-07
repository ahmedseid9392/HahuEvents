# HahuEvents

HahuEvents is an event registration management application for administrators and organizers. It includes a Windows Forms desktop application, an ASP.NET Core API project, and a shared Entity Framework Core data layer with SQL Server support.

## Features

- Administrator and organizer login
- Organizer account registration and management
- Event creation, editing, publishing, and cancellation
- Participant registration with duplicate and capacity checks
- Attendance status tracking
- Administrator and organizer dashboards
- Entity Framework Core entities and migrations for SQL Server

## Implementation Roadmap

The following GitHub issues track planned integration, feature, validation, testing, and documentation work:

1. [Connect WinForms Desktop to Business API](https://github.com/ahmedseid9392/HahuEvents/issues/16)
2. [Implement User Authentication](https://github.com/ahmedseid9392/HahuEvents/issues/17)
3. [Implement Role-Based Authorization](https://github.com/ahmedseid9392/HahuEvents/issues/18)
4. [Implement Admin Dashboard and Overview](https://github.com/ahmedseid9392/HahuEvents/issues/19)
5. [Implement Admin Organizer Management](https://github.com/ahmedseid9392/HahuEvents/issues/20)
6. [Implement Organizer Event Management](https://github.com/ahmedseid9392/HahuEvents/issues/15)
7. [Implement Admin All-Events Management and Filters](https://github.com/ahmedseid9392/HahuEvents/issues/21)
8. [Implement Participant Management](https://github.com/ahmedseid9392/HahuEvents/issues/22)
9. [Implement Event Registration Management](https://github.com/ahmedseid9392/HahuEvents/issues/14)
10. [Implement Attendance Management](https://github.com/ahmedseid9392/HahuEvents/issues/23)
11. [Implement Reports and Statistics](https://github.com/ahmedseid9392/HahuEvents/issues/24)
12. [Implement User Profile and Settings](https://github.com/ahmedseid9392/HahuEvents/issues/25)
13. [Improve API and Desktop Validation](https://github.com/ahmedseid9392/HahuEvents/issues/26)
14. [Perform Integration Testing and Final Validation](https://github.com/ahmedseid9392/HahuEvents/issues/27)
15. [Prepare Final Documentation and Deployment Guide](https://github.com/ahmedseid9392/HahuEvents/issues/28)
16. [Improve Desktop UI/UX Consistency](https://github.com/ahmedseid9392/HahuEvents/issues/29)

## Project Structure

```text
HahuEvents/
├── HahuEvents.slnx
└── src/
    ├── HahuEvents.Desktop/
    │   ├── Forms/
    │   ├── DTOs/
    │   ├── Services/
    │   └── HahuEvents.Desktop.csproj
    ├── HahuEvents.BusinessApi/
    │   ├── Controllers/
    │   ├── DTOs/
    │   ├── Program.cs
    │   └── HahuEvents.BusinessApi.csproj
    └── HahuEvents.Data/
        ├── Context/
        ├── Entities/
        ├── Migrations/
        └── HahuEvents.Data.csproj
```

## Technology

| Component | Technology |
|---|---|
| Desktop UI | C# 14, .NET 10, Windows Forms |
| API | ASP.NET Core 10 |
| Database access | Entity Framework Core 10 |
| Database | SQL Server |
| API documentation | OpenAPI |

## Getting Started

### Prerequisites

- Windows 10 or later
- .NET 10 SDK
- Visual Studio 2026 or a compatible IDE with the Windows desktop workload
- SQL Server for running the API data layer

### Run the Desktop Application

1. Clone the repository:

   ```powershell
   git clone https://github.com/ahmedseid9392/HahuEvents.git
   cd HahuEvents
   ```

2. Open `HahuEvents.slnx` in Visual Studio.

3. Configure and start the API as described below.

4. Set `HahuEvents.Desktop` as the startup project and run it.

The Desktop app authenticates through the API. Organizer registration creates an API account, and signing out clears the in-memory bearer token.

### Desktop Accounts

There are no hard-coded accounts or passwords. Organizers can register from the login screen. The API can seed an Administrator account using the secret configuration described below.

### Run the API

1. Update `ConnectionStrings:DefaultConnection` in `src/HahuEvents.BusinessApi/appsettings.json` if needed.

2. Apply the existing migrations:

   ```powershell
   dotnet ef database update --project src/HahuEvents.Data --startup-project src/HahuEvents.BusinessApi
   ```

3. If User Secrets has not been initialized for the API project, run this once:

   ```powershell
   dotnet user-secrets init --project src/HahuEvents.BusinessApi
   ```

4. Configure the JWT signing key and choose a strong administrator password:

   ```powershell
   $bytes = New-Object byte[] 32
   $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
   $rng.GetBytes($bytes)
   $key = [Convert]::ToBase64String($bytes)
   dotnet user-secrets set "Jwt:SigningKey" $key --project src/HahuEvents.BusinessApi
   $adminPassword = Read-Host "Choose a strong admin password"
   dotnet user-secrets set "AdminSeed:Password" $adminPassword --project src/HahuEvents.BusinessApi
   Remove-Variable adminPassword
   ```

   The seed uses username `admin` and full name `HahuEvents Administrator`. On startup, the API creates this account if the username does not already exist. Its password is hashed before it is stored. Keep the seed password private and do not commit it.

5. Start the API:

   ```powershell
   dotnet run --project src/HahuEvents.BusinessApi
   ```

The API uses the `Server=localhost;Database=HahuEventsDb;Trusted_Connection=True;TrustServerCertificate=True` local SQL Server connection configured in `appsettings.json`. Update it for your SQL Server instance before running migrations or the API.

OpenAPI is enabled in the Development environment.

## Development

The solution contains three projects:

- `HahuEvents.Desktop` provides the Windows Forms interface and API DTOs.
- `HahuEvents.BusinessApi` provides the ASP.NET Core host and controller project.
- `HahuEvents.Data` provides the EF Core context, entities, configuration, and migrations.

When changing models or database relationships, update the EF Core entities and create a migration through the API startup project.

## Business Rules

The current business rules for events and registration are documented in [`src/HahuEvents.Desktop/doc/business-rules.md`](src/HahuEvents.Desktop/doc/business-rules.md).
