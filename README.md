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

## Project Structure

```text
HahuEvents/
├── HahuEvents.slnx
└── src/
    ├── HahuEvents.Desktop/
    │   ├── Forms/
    │   ├── Models/
    │   ├── Services/
    │   └── HahuEvents.Desktop.csproj
    ├── HahuEvents.BusinessApi/
    │   ├── Controllers/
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

3. Set `HahuEvents.Desktop` as the startup project.

4. Run the project.

The desktop project currently stores users and event data in memory. Data entered during a desktop session is not persisted after the application closes.

### Desktop Accounts

The desktop authentication service includes these sample accounts:

| Role | Username | Password |
|---|---|---|
| Administrator | `admin` | `123` |
| Organizer | `organizer` | `123` |

Additional organizers can be registered through the desktop registration form.

### Run the API

1. Update `ConnectionStrings:DefaultConnection` in `src/HahuEvents.BusinessApi/appsettings.json` if needed.

2. Apply the existing migrations:

   ```powershell
   dotnet ef database update --project src/HahuEvents.Data --startup-project src/HahuEvents.BusinessApi
   ```

3. Start the API:

   ```powershell
   dotnet run --project src/HahuEvents.BusinessApi
   ```

The API uses the `Server=localhost;Database=HahuEventsDb;Trusted_Connection=True;TrustServerCertificate=True` local SQL Server connection configured in `appsettings.json`. Update it for your SQL Server instance before running migrations or the API.

OpenAPI is enabled in the Development environment.

## Development

The solution contains three projects:

- `HahuEvents.Desktop` provides the Windows Forms interface and in-memory services.
- `HahuEvents.BusinessApi` provides the ASP.NET Core host and controller project.
- `HahuEvents.Data` provides the EF Core context, entities, configuration, and migrations.

When changing models or database relationships, update the EF Core entities and create a migration through the API startup project.

## Business Rules

The current business rules for events and registration are documented in [`src/HahuEvents.Desktop/doc/business-rules.md`](src/HahuEvents.Desktop/doc/business-rules.md).
