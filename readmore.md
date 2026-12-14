# HahuEvents

A three-tier event management system built on .NET 10. It consists of a shared data library, an ASP.NET Core REST API, and a Windows Forms desktop client. Organizers create and manage events; administrators oversee the whole platform; participants are registered by organizers and their attendance tracked.

---

## Table of Contents

1. [Solution Structure](#1-solution-structure)
2. [Project 1 — HahuEvents.Data](#2-project-1--hahueventsdata)
   - [Folder: Context](#21-folder-context)
   - [Folder: Entities](#22-folder-entities)
   - [Folder: Migrations](#23-folder-migrations)
   - [Entity Relationships](#24-entity-relationships)
3. [Project 2 — HahuEvents.BusinessApi](#3-project-2--hahueventsbusinessapi)
   - [Folder: Configuration](#31-folder-configuration)
   - [Folder: DTOs](#32-folder-dtos)
   - [Folder: Interfaces](#33-folder-interfaces)
   - [Folder: Services](#34-folder-services)
   - [Folder: Controllers](#35-folder-controllers)
   - [Program.cs (API)](#36-programcs-api)
4. [Project 3 — HahuEvents.Desktop](#4-project-3--hahueventsdesktop)
   - [Folder: DTOs](#41-folder-dtos)
   - [Folder: Services](#42-folder-services)
   - [Folder: Forms](#43-folder-forms)
   - [Program.cs (Desktop)](#44-programcs-desktop)
5. [System Flow](#5-system-flow)
6. [File Interaction Map](#6-file-interaction-map)
7. [Setup and Configuration](#7-setup-and-configuration)

---

## 1. Solution Structure

```
HahuEvents/
├── HahuEvents.slnx                  ← Solution file
└── src/
    ├── HahuEvents.Data/             ← Shared data layer (entities + EF Core context)
    ├── HahuEvents.BusinessApi/      ← ASP.NET Core Web API
    └── HahuEvents.Desktop/          ← Windows Forms desktop client
```

**Dependency direction:**

```
HahuEvents.Desktop
        │  (HTTP/JSON over REST)
HahuEvents.BusinessApi
        │  (project reference)
HahuEvents.Data
        │  (EF Core)
SQL Server Database
```

The Desktop project has **no direct project reference** to either Data or BusinessApi. All communication goes through HTTP calls to the API.

---

## 2. Project 1 — HahuEvents.Data

**Purpose:** Defines the database schema using Entity Framework Core and provides the `AppDbContext` that the API injects. Nothing in this project contains business logic; it is purely a data-access contract.

**Target Framework:** .NET 10  
**Key Package:** `Microsoft.EntityFrameworkCore.SqlServer 10.0.0`

---

### 2.1 Folder: Context

#### `AppDbContext.cs`

The single EF Core database context for the entire application.

| Member | Purpose |
|---|---|
| `DbSet<User> Users` | Maps to the `Users` table |
| `DbSet<Event> Events` | Maps to the `Events` table |
| `DbSet<Participant> Participants` | Maps to the `Participants` table |
| `DbSet<Registration> Registrations` | Maps to the `Registrations` table |
| `OnModelCreating(ModelBuilder)` | Configures constraints and relationships using the Fluent API |

**Constraints configured in `OnModelCreating`:**

- `User.Username` — unique index, required, max 50 characters
- `Event → User` — many events to one organizer; delete restricted (cannot delete a user who owns events)
- `Registration → Event` — many registrations to one event; delete restricted
- `Registration → Participant` — many registrations to one participant; delete restricted
- `Registration(EventId, ParticipantId)` — unique composite index, preventing duplicate registrations

---

### 2.2 Folder: Entities

Each file represents one database table.

#### `User.cs`

Represents an authenticated account — either an Organizer or an Administrator.

| Property | Type | Purpose |
|---|---|---|
| `Id` | `int` | Primary key |
| `FullName` | `string` | Display name |
| `Username` | `string` | Unique login name |
| `PasswordHash` | `string` | BCrypt/PBKDF2 hash stored by ASP.NET Core's `IPasswordHasher<T>` |
| `Role` | `string` | Either `"Organizer"` or `"Administrator"` |
| `IsActive` | `bool` | Soft-disable flag; inactive users cannot log in |
| `CreatedAt` | `DateTime` | Account creation timestamp (UTC) |
| `Events` | `ICollection<Event>` | Navigation property — events this user organizes |

#### `Event.cs`

Represents a single event created by an organizer.

| Property | Type | Purpose |
|---|---|---|
| `Id` | `int` | Primary key |
| `Title` | `string` | Event name |
| `Description` | `string` | Full description |
| `EventDate` | `DateTime` | When the event takes place |
| `Location` | `string` | Venue or address |
| `Capacity` | `int` | Maximum number of participants |
| `Status` | `string` | Lifecycle state: `"Draft"`, `"Published"`, or `"Cancelled"` |
| `OrganizerId` | `int` | Foreign key → `User.Id` |
| `Organizer` | `User` | Navigation property |
| `Registrations` | `ICollection<Registration>` | Navigation property — all registrations for this event |

#### `Participant.cs`

Represents a person registered for one or more events. Participants are not system users; they have no login.

| Property | Type | Purpose |
|---|---|---|
| `Id` | `int` | Primary key |
| `FullName` | `string` | Participant's name |
| `Email` | `string` | Used as a unique identifier when looking up existing participants |
| `Phone` | `string` | Contact number |
| `Registrations` | `ICollection<Registration>` | Navigation property |

#### `Registration.cs`

The join record between an Event and a Participant. Also stores attendance state.

| Property | Type | Purpose |
|---|---|---|
| `Id` | `int` | Primary key |
| `EventId` | `int` | Foreign key → `Event.Id` |
| `ParticipantId` | `int` | Foreign key → `Participant.Id` |
| `RegistrationDate` | `DateTime` | When the registration was created (UTC) |
| `Status` | `string` | Registration state — currently always `"Pending"` |
| `AttendanceStatus` | `string` | `"NotMarked"`, `"Present"`, or `"Absent"` |
| `Event` | `Event` | Navigation property |
| `Participant` | `Participant` | Navigation property |

---

### 2.3 Folder: Migrations

Contains EF Core migration files generated by the `dotnet ef migrations add` command.

| File | Purpose |
|---|---|
| `20261125162012_InitialCreate.cs` | Creates all four tables with their columns, indexes, and foreign keys |
| `20261125162012_InitialCreate.Designer.cs` | Auto-generated EF Core model snapshot for the migration |
| `AppDbContextModelSnapshot.cs` | Tracks the current state of the model so EF Core can diff future migrations |

These files are never edited manually. Apply them with:

```bash
dotnet ef database update --project src/HahuEvents.Data --startup-project src/HahuEvents.BusinessApi
```

---

### 2.4 Entity Relationships

```
User (Organizer / Administrator)
 └─── 1:N ──► Event
                └─── 1:N ──► Registration
                                 └─── N:1 ──► Participant
```

- One user organizes many events.
- One event has many registrations.
- One participant has many registrations (they can attend multiple events).
- Each (Event, Participant) pair is unique — no double-booking.

---

## 3. Project 2 — HahuEvents.BusinessApi

**Purpose:** The authoritative backend. Exposes a JWT-secured REST API consumed by the Desktop client. Owns all business logic, validation, and database writes.

**Target Framework:** .NET 10 (ASP.NET Core Web API)  
**Key Packages:** `Microsoft.AspNetCore.Authentication.JwtBearer`, `Swashbuckle.AspNetCore`, `Microsoft.EntityFrameworkCore.Tools`

---

### 3.1 Folder: Configuration

#### `JwtOptions.cs`

Strongly-typed binding for the `Jwt` section in `appsettings.json`.

| Property | Maps to config key | Purpose |
|---|---|---|
| `Issuer` | `Jwt:Issuer` | Token issuer claim |
| `Audience` | `Jwt:Audience` | Token audience claim |
| `SigningKey` | `Jwt:SigningKey` | HMAC-SHA256 secret (must be ≥ 32 bytes) |
| `AccessTokenMinutes` | `Jwt:AccessTokenMinutes` | Token lifetime in minutes |

`Program.cs` reads this section at startup and throws `InvalidOperationException` if any value is missing or the signing key is too short.

---

### 3.2 Folder: DTOs

Data Transfer Objects are the shapes of JSON sent to and from the API. They are separate from entities to decouple the HTTP surface from the database schema.

| File | DTOs inside | Direction |
|---|---|---|
| `LoginRequestDto.cs` | `LoginRequestDto` | Client → API |
| `RegisterOrganizerRequestDto.cs` | `RegisterOrganizerRequestDto` | Client → API |
| `AuthenticatedUserDto.cs` | `AuthenticatedUserDto` | API → Client (embedded in auth response) |
| `AuthResponseDto.cs` | `AuthResponseDto` | API → Client (token + user info) |
| `CreateEventDto.cs` | `CreateEventDto` | Client → API |
| `UpdateEventDto.cs` | `UpdateEventDto` | Client → API |
| `EventResponseDto.cs` | `EventResponseDto` | API → Client |
| `CreateParticipantRegistrationRequestDto.cs` | `CreateParticipantRegistrationRequestDto` | Client → API |
| `RegistrationResponseDto.cs` | `RegistrationResponseDto` | API → Client |
| `RegistrationCreateResult.cs` | `RegistrationCreateResult`, `RegistrationFailure` (enum) | Internal service result |
| `UpdateAttendanceRequestDto.cs` | `UpdateAttendanceRequestDto` | Client → API |
| `EventReportDto.cs` | `EventReportDto` | API → Client |
| `AdminDashboardDto.cs` | `AdminDashboardDto` | API → Client |
| `AdminOrganizerDto.cs` | `AdminOrganizerDto` | API → Client |
| `UpdateOrganizerStatusDto.cs` | `UpdateOrganizerStatusDto` | Client → API |

---

### 3.3 Folder: Interfaces

Contracts that enable dependency injection and separate the "what" from the "how".

| File | Interface | Implemented by |
|---|---|---|
| `IAuthRepository.cs` | `IAuthRepository` | `AuthRepository` |
| `IAuthService.cs` | `IAuthService` | `AuthService` |
| `IEventRepository.cs` | `IEventRepository` | `EventRepository` |
| `IEventService.cs` | `IEventService` | `EventService` |
| `IRegistrationRepository.cs` | `IRegistrationRepository` | `RegistrationRepository` |
| `IRegistrationService.cs` | `IRegistrationService` | `RegistrationService` |
| `IReportRepository.cs` | `IReportRepository` | `ReportRepository` |
| `IReportService.cs` | `IReportService` | `ReportService` |
| `EventReportRow.cs` | — (record) | Internal projection used between `ReportRepository` and `ReportService` |

---

### 3.4 Folder: Services

Contains both repositories (database access) and services (business logic). They are co-located here by convention of this project.

#### `AuthRepository.cs` — implements `IAuthRepository`

| Method | What it does |
|---|---|
| `GetByUsernameAsync` | Case-insensitive lookup of a `User` by username |
| `UsernameExistsAsync` | Returns `true` if the username is already taken |
| `AddAsync` | Inserts a new `User`; catches SQL unique-constraint violations (codes 2601/2627) and returns `false` instead of throwing |
| `UpdateAsync` | Saves changes to an existing `User` (used for password rehash) |

#### `AuthService.cs` — implements `IAuthService`

| Method | What it does |
|---|---|
| `RegisterOrganizerAsync` | Checks username uniqueness, hashes the password with `IPasswordHasher<User>`, persists the user, and calls `CreateAuthResponse` |
| `LoginAsync` | Fetches the user, verifies the password, rehashes if needed, calls `CreateAuthResponse` |
| `CreateAuthResponse` (private) | Builds a JWT with claims `(NameIdentifier, Name, username, Role)`, signs it with HMAC-SHA256, and returns `AuthResponseDto` |

#### `EventRepository.cs` — implements `IEventRepository`

| Method | What it does |
|---|---|
| `GetAllAsync` | Loads all events with their registration counts using an EF projection |
| `GetByOrganizerAsync` | Loads events filtered by `OrganizerId`, ordered by `EventDate` |
| `GetByIdAsync` | Loads a single event by primary key |
| `AddAsync` | Inserts a new event and saves |
| `UpdateAsync` | Marks event as modified and saves |
| `DeleteAsync` | Removes the event and saves |
| `ExistsAsync` | Returns `true` if an event with the given ID exists |
| `OrganizerExistsAsync` | Returns `true` if an active organizer with the given ID exists |
| `GetEventsWithRegistrationCountsAsync` (private) | Shared projection query that returns `(Event, RegistrationCount)` tuples |

#### `EventService.cs` — implements `IEventService`

| Method | What it does |
|---|---|
| `GetAllAsync` | Gets all events from the repository and maps to `EventResponseDto` |
| `GetByOrganizerAsync` | Same but scoped to one organizer |
| `GetByIdAsync` | Returns a single event DTO or null |
| `CreateAsync` | Validates title, date, capacity, location, and organizer; creates the `Event` entity with status `"Draft"` |
| `UpdateAsync` | Validates all fields and allowed statuses (`Draft`/`Published`/`Cancelled`); updates and saves |
| `DeleteAsync` | Verifies the event exists, then deletes |
| `ValidateEvent` (private static) | Shared validation — title non-empty, date in the future, capacity > 0 |
| `MapToResponse` (private static) | Converts `Event` entity → `EventResponseDto` |

#### `RegistrationRepository.cs` — implements `IRegistrationRepository`

| Method | What it does |
|---|---|
| `GetEventForOrganizerAsync` | Returns the event only if `OrganizerId` matches — ownership check |
| `GetForEventAsync` | Returns all registrations for an event with participants included, newest first |
| `GetParticipantByEmailAsync` | Case-insensitive participant lookup by email |
| `RegistrationExistsAsync` | Checks for a duplicate (EventId, ParticipantId) pair |
| `GetRegistrationCountAsync` | Returns the count of registrations for capacity enforcement |
| `GetRegistrationAsync` | Fetches one registration by ID and event ID with participant included |
| `AddAsync` | Inserts a registration and saves |
| `SaveChangesAsync` | Saves pending EF changes (used after attendance update) |

#### `RegistrationService.cs` — implements `IRegistrationService`

| Method | What it does |
|---|---|
| `GetForEventAsync` | Verifies organizer ownership, then returns mapped registration DTOs or null |
| `RegisterAsync` | Checks ownership → event not cancelled → participant lookup or creation → duplicate check → capacity check → inserts registration. Returns a `RegistrationCreateResult` with either the DTO or a `RegistrationFailure` enum value |
| `UpdateAttendanceAsync` | Verifies organizer ownership and registration existence; normalizes and saves the new attendance status |
| `NormalizeAttendanceStatus` (private static) | Case-insensitive match against `["Present", "Absent", "NotMarked"]`; throws on invalid input |
| `MapToResponse` (private static) | Converts `Registration` entity → `RegistrationResponseDto` |

#### `ReportRepository.cs` — implements `IReportRepository`

| Method | What it does |
|---|---|
| `GetEventReportRowsAsync` | Queries events (optionally filtered by `organizerId`), projects each event into an `EventReportRow` record containing counts of Present/Absent/NotMarked registrations in a single SQL query |

#### `ReportService.cs` — implements `IReportService`

| Method | What it does |
|---|---|
| `GetOrganizerReportAsync` | Calls the repository scoped to one organizer; maps to `EventReportDto` with calculated `AttendanceRate` |
| `GetSystemReportAsync` | Same but for all events (admin-level) |
| `MapToResponse` (private static) | Converts `EventReportRow` → `EventReportDto`; attendance rate = `Present / Registrations * 100`, rounded to one decimal |

#### `AdminDashboardService.cs`

A direct-to-DbContext service (no repository layer) for admin dashboard queries.

| Method | What it does |
|---|---|
| `GetDashboardAsync` | Runs four count queries and one event projection (Published or upcoming); returns `AdminDashboardDto` |
| `GetOrganizersAsync` | Returns all users with `Role == "Organizer"` as `AdminOrganizerDto` list |
| `UpdateOrganizerStatusAsync` | Finds the organizer, toggles `IsActive`, saves, and returns updated `AdminOrganizerDto` |

#### `AdminSeeder.cs`

A startup utility that creates the first administrator account if it does not exist.

| Method | What it does |
|---|---|
| `SeedAsync` | Validates input lengths, checks username uniqueness, hashes the password, and inserts the admin user with `Role = "Administrator"` |

#### `GlobalExceptionHandler.cs`

Implements `IExceptionHandler`. Catches unhandled exceptions and returns a RFC 9457 `ProblemDetails` JSON response with an appropriate HTTP status code, preventing stack traces from leaking to clients.

---

### 3.5 Folder: Controllers

Each controller maps HTTP routes to service methods and handles authorization.

#### `AuthController.cs` — `POST /api/auth/organizers/register`, `POST /api/auth/login`, `GET /api/auth/me`

| Endpoint | Auth | What it does |
|---|---|---|
| `POST /api/auth/organizers/register` | None | Calls `IAuthService.RegisterOrganizerAsync`; returns 201 with `AuthResponseDto` or 409 Conflict if username taken |
| `POST /api/auth/login` | None | Calls `IAuthService.LoginAsync`; returns 200 with `AuthResponseDto` or 401 Unauthorized |
| `GET /api/auth/me` | Bearer token | Reads claims from the validated JWT and returns `AuthenticatedUserDto` |

#### `EventsController.cs` — `GET/POST/PUT/DELETE /api/events`

| Endpoint | Auth | What it does |
|---|---|---|
| `GET /api/events` | None | Returns all events |
| `GET /api/events/mine` | Organizer | Returns events owned by the caller (reads `NameIdentifier` claim) |
| `GET /api/events/{id}` | None | Returns one event or 404 |
| `POST /api/events` | None* | Creates an event |
| `PUT /api/events/{id}` | None* | Updates an event |
| `DELETE /api/events/{id}` | None* | Deletes an event |

*Create/Update/Delete do not enforce auth at the controller level beyond what `Program.cs` registers — the Desktop client always sends a Bearer token.

#### `RegistrationsController.cs` — `GET/POST/PATCH /api/events/{eventId}/registrations`

Requires `Organizer` role for all endpoints. Ownership is verified in the service layer (the event must belong to the calling organizer).

| Endpoint | What it does |
|---|---|
| `GET /api/events/{eventId}/registrations` | Lists registrations for the organizer's event |
| `POST /api/events/{eventId}/registrations` | Registers a participant; returns 201, 404 (event not found), or 409 (cancelled / full / duplicate) |
| `PATCH /api/events/{eventId}/registrations/{registrationId}/attendance` | Updates attendance status to Present/Absent/NotMarked |

The private helper `TryGetOrganizerId` extracts the organizer's ID from the JWT claims.

#### `ReportsController.cs` — `GET /api/reports/mine`, `GET /api/reports/system`

| Endpoint | Auth | What it does |
|---|---|---|
| `GET /api/reports/mine` | Organizer | Per-event registration and attendance totals for the caller's events |
| `GET /api/reports/system` | Admin/Administrator | Same totals across all events on the platform |

#### `AdminController.cs` — `GET/PUT /api/admin`

Requires `Admin` or `Administrator` role for all endpoints.

| Endpoint | What it does |
|---|---|
| `GET /api/admin/dashboard` | Returns platform-wide counts and upcoming event list |
| `GET /api/admin/organizers` | Returns all organizer accounts |
| `PUT /api/admin/organizers/{id}/status` | Activates or deactivates an organizer account |

---

### 3.6 `Program.cs` (API)

The startup file configures and runs the application in this order:

1. **EF Core** — binds `AppDbContext` to SQL Server using `ConnectionStrings:DefaultConnection`
2. **JWT validation** — reads `JwtOptions` from config; throws at startup if the signing key is too short or values are missing
3. **Authentication middleware** — `JwtBearerDefaults`, validates issuer, audience, signing key, and lifetime (30-second clock skew)
4. **DI registrations** — all repository/service pairs are registered as `Scoped`; `AdminSeeder` and `AdminDashboardService` are also scoped
5. **Global exception handler** — `GlobalExceptionHandler` registered via `AddExceptionHandler<T>`
6. **Admin seeding** — if `AdminSeed:Password` is set in config (secrets/environment), `AdminSeeder.SeedAsync` runs at startup
7. **Middleware pipeline** — `UseExceptionHandler → UseSwagger (dev only) → UseHttpsRedirection → UseAuthentication → UseAuthorization → MapControllers`

---

## 4. Project 3 — HahuEvents.Desktop

**Purpose:** A Windows Forms application that provides a graphical interface for organizers and administrators. It communicates with the API exclusively via HTTP/JSON — it has no knowledge of EF Core or the database.

**Target Framework:** .NET 10 (Windows)

---

### 4.1 Folder: DTOs

Mirror DTOs that match the API's JSON shapes. They exist so the Desktop project does not reference the API project.

| File | Types | Purpose |
|---|---|---|
| `AuthDtos.cs` | `LoginRequestDto`, `RegisterOrganizerRequestDto`, `AuthenticatedUserDto`, `AuthResponseDto`, `ApiProblemDetails` | Auth request/response shapes and RFC 9457 error parsing |
| `EventDto.cs` | `EventDto` | Event data received from the API |
| `CreateEventDto.cs` | `CreateEventDto` | Payload sent when creating an event |
| `UpdateEventDto.cs` | `UpdateEventDto` | Payload sent when updating an event |
| `RegistrationDto.cs` | `CreateParticipantRegistrationDto`, `UpdateAttendanceDto`, `RegistrationDto` | Registration request and response shapes |
| `EventReportDto.cs` | `EventReportDto` | Per-event report row |
| `AdminDashboardDto.cs` | `AdminDashboardDto` | Dashboard summary data |
| `AdminOrganizerDto.cs` | `AdminOrganizerDto` | Organizer management data |

---

### 4.2 Folder: Services

Each service wraps one logical group of API endpoints. All services receive `ApiClient` by constructor injection.

#### `ApiClient.cs`

The shared HTTP client wrapper. Created once in `Program.cs` and injected into every service.

| Member | Purpose |
|---|---|
| `HttpClient` | The underlying `System.Net.Http.HttpClient` with `BaseAddress` and `Accept: application/json` header set |
| `SetAccessToken(string)` | Sets `Authorization: Bearer <token>` on all subsequent requests |
| `ClearAccessToken()` | Removes the Authorization header (called on logout) |

#### `AuthApiService.cs`

| Method | API call | What it does |
|---|---|---|
| `LoginAsync` | `POST /api/auth/login` | Sends credentials; calls `SetAccessToken` on success |
| `RegisterOrganizerAsync` | `POST /api/auth/organizers/register` | Registers a new organizer; calls `SetAccessToken` on success |
| `Logout` | — | Calls `ApiClient.ClearAccessToken` |
| `SendAuthenticationRequestAsync` (private) | Shared logic | Posts JSON, reads `AuthResponseDto`, throws `HttpRequestException` with the API's `ProblemDetails` title on failure |

#### `EventApiService.cs`

| Method | API call | What it does |
|---|---|---|
| `GetAllAsync` | `GET /api/events` | Returns all events |
| `GetMineAsync` | `GET /api/events/mine` | Returns the caller's events |
| `GetByIdAsync` | `GET /api/events/{id}` | Returns one event |
| `CreateAsync` | `POST /api/events` | Creates an event; returns the created DTO |
| `UpdateAsync` | `PUT /api/events/{id}` | Updates an event |
| `DeleteAsync` | `DELETE /api/events/{id}` | Deletes an event |

#### `RegistrationApiService.cs`

| Method | API call | What it does |
|---|---|---|
| `GetForEventAsync` | `GET /api/events/{eventId}/registrations` | Returns all registrations for an event |
| `RegisterParticipantAsync` | `POST /api/events/{eventId}/registrations` | Registers a participant; throws with the API error title on failure |
| `UpdateAttendanceAsync` | `PATCH /api/events/{eventId}/registrations/{id}/attendance` | Updates attendance status |

#### `ReportApiService.cs`

| Method | API call | What it does |
|---|---|---|
| `GetMineAsync` | `GET /api/reports/mine` | Fetches the organizer's event report |
| `GetSystemAsync` | `GET /api/reports/system` | Fetches the platform-wide report (admin only) |

#### `AdminDashboardApiService.cs`

| Method | API call | What it does |
|---|---|---|
| `GetDashboardAsync` | `GET /api/admin/dashboard` | Fetches platform counts and event list |
| `GetOrganizersAsync` | `GET /api/admin/organizers` | Fetches all organizer accounts |
| `UpdateOrganizerStatusAsync` | `PUT /api/admin/organizers/{id}/status` | Activates or deactivates an organizer |

---

### 4.3 Folder: Forms

Each `.cs` file contains the form's event handlers and logic. The `.Designer.cs` companion file is auto-generated by the Windows Forms designer and holds control layout code. The `.resx` file stores embedded resources such as images.

#### `LoginForm.cs`

The application's entry point form. Shown when the app starts and re-shown after logout.

| Method | Purpose |
|---|---|
| `btnLogin_Click` | Validates non-empty input, calls `AuthApiService.LoginAsync`, then calls `OpenDashboard` |
| `btnOpenRegister_Click` | Opens `RegisterForm` as a modal dialog; on `DialogResult.OK` calls `OpenDashboard` with the returned authentication |
| `OpenDashboard` | Switches on `Role` to open either `OrganizerDashboardForm` or `AdminDashboardForm`; hides `LoginForm` while the dashboard is open; calls `Logout` and re-shows itself when the dashboard closes |
| `chkShowPassword_CheckedChanged` | Toggles password visibility |

**Routing logic:**

```
Role == "ORGANIZER"       → OrganizerDashboardForm
Role == "ADMIN" / "ADMINISTRATOR" → AdminDashboardForm
Anything else             → access denied, logout
```

#### `RegisterForm.cs`

A modal dialog for new organizer self-registration.

| Method | Purpose |
|---|---|
| `btnRegister_Click` | Validates required fields, password confirmation, and minimum length (8 characters); calls `AuthApiService.RegisterOrganizerAsync`; sets `DialogResult = OK` and exposes `Authentication` property on success |
| `btnBackToLogin_Click` | Closes the form (returns `Cancel`) |
| `chkShowPassword_CheckedChanged` | Toggles visibility on both password fields |

The `Authentication` property is read by `LoginForm` after the dialog closes.

#### `OrganizerDashboardForm.cs`

The main workspace for organizers. Contains five views toggled by a sidebar navigation: Dashboard, My Events, Create Event, Registrations, Attendance, and My Reports.

| Method | Purpose |
|---|---|
| `OrganizerDashboardForm_Load` | Triggers `LoadOrganizerEventsAsync` on first show |
| `LoadOrganizerEventsAsync` | Calls `EventApiService.GetMineAsync`; populates `dgvMyEvents` and summary cards |
| `UpdateSummaryCards` | Updates four stat labels: total events, published, registrations, upcoming |
| `ShowDashboardView` / `ShowMyEventsView` | Switches visible panels and nav button highlight |
| `ApplyEventFilters` | Filters `dgvMyEvents` rows in-place by title/location text and status combo |
| `btnCreateEvent_Click` | Opens `OrganizerEventForm` as a modal; on OK, posts to `EventApiService.CreateAsync` |
| `EditSelectedEvent_Click` | Opens `OrganizerEventForm` pre-populated with the selected event; on OK, calls `EventApiService.UpdateAsync` |
| `DeleteSelectedEvent_Click` | Confirms with the user, then calls `EventApiService.DeleteAsync` |
| `dgvMyEvents_MouseDown` | Detects right-click on a row and shows the context menu (Edit / Delete) |
| `dgvMyEvents_CellDoubleClick` | Shows a detail popup for the selected event |
| `btnRegistrations_Click` | Switches to Registrations panel; loads events into `cmbRegistrationEvent` |
| `LoadRegistrationEventsAsync` | Refreshes the event dropdown and loads registrations for the selected event |
| `RegistrationEventSelector_SelectedIndexChanged` | Reloads registrations when the user picks a different event |
| `LoadRegistrationsAsync` | Calls `RegistrationApiService.GetForEventAsync`; populates `dgvRegistrations` |
| `RegisterParticipant_Click` | Opens `ParticipantRegistrationForm`; on OK, calls `RegistrationApiService.RegisterParticipantAsync` |
| `btnAttendance_Click` | Switches to Attendance panel; loads events into `cmbAttendanceEvent` |
| `LoadAttendanceEventsAsync` | Same pattern as registration loading but for attendance |
| `LoadAttendanceAsync` | Loads registrations with their attendance status into `dgvAttendance` |
| `SetSelectedAttendance_Click` | Handles Present / Absent / Clear buttons; calls `RegistrationApiService.UpdateAttendanceAsync` |
| `UpdateAttendanceSummary` | Recalculates and displays present/absent/not-marked counts |
| `btnMyReports_Click` | Switches to Reports panel; calls `LoadOrganizerReportsAsync` |
| `LoadOrganizerReportsAsync` | Calls `ReportApiService.GetMineAsync`; populates `dgvReports` and a summary label |
| `btnLogout_Click` | Confirms logout, calls `AuthApiService.Logout`, closes the form |

#### `OrganizerEventForm.cs`

A modal dialog used for both creating and editing events. Used by `OrganizerDashboardForm`.

| Property | Purpose |
|---|---|
| `SavedEvent` | Holds the `EventDto` built from form fields; read by the caller after `DialogResult.OK` |
| `IsUpdate` | True when an existing event was passed to the constructor |

| Method | Purpose |
|---|---|
| `OrganizerEventForm(int organizerId, EventDto?)` | Validates organizer ID and ownership; calls `LoadEventDetails` if editing |
| `ConfigureForm` | Populates status combo, sets date format; sets title to "Create Event" or "Edit Event" |
| `LoadEventDetails` | Pre-fills all controls with the existing event's data |
| `btnSaveEvent_Click` | Validates title (required), location (required), date (must be future), status (must be selected); builds and sets `SavedEvent`; closes with `OK` |
| `btnClear_Click` | Resets all fields to defaults |
| `btnCancel_Click` | Closes with `Cancel` |

#### `ParticipantRegistrationForm.cs`

A compact modal dialog that collects participant details before registration.

| Property | Purpose |
|---|---|
| `ParticipantName` | Trimmed value of the name text box |
| `Email` | Trimmed value of the email text box |
| `Phone` | Trimmed value of the phone text box |

| Method | Purpose |
|---|---|
| `ParticipantRegistrationForm(string eventTitle)` | Sets the label to "Register for: {eventTitle}" |
| `RegisterButton_Click` | Validates that name and email are non-empty; sets `DialogResult = OK` |

#### `AdminDashboardForm.cs`

The main workspace for administrators. Contains four views: Dashboard, All Events, Manage Organizers, and System Reports.

| Method | Purpose |
|---|---|
| `AdminDashboardForm_Load` | Triggers `LoadDashboardAsync` |
| `LoadDashboardAsync` | Calls `AdminDashboardApiService.GetDashboardAsync`; populates four stat labels and the events grid |
| `LoadAllEventsAsync` | Calls `EventApiService.GetAllAsync`; populates organizer ID filter combo and events grid |
| `ShowDashboardView` / `ShowAllEventsView` / `ShowOrganizersView` / `ShowReportsView` | Switch the visible panel and highlight the active nav button |
| `SetActiveView` | Single method that shows/hides panels and toggles button colors |
| `PopulateEventsGrid` | Fills `dgvAllEvents` with event rows; tags each row with the `EventDto` |
| `ApplyEventFilters` | Filters events by title, location, status, organizer ID, and date range |
| `dgvAllEvents_CellContentClick` | Detects clicks on the "View Details" button column and shows a detail popup |
| `PopulateOrganizersGrid` | Fills `_organizersGrid` with organizer rows filtered by the search box; tags each row with `AdminOrganizerDto` |
| `OrganizerGrid_CellContentClick` | Handles Details button (shows info popup) and StatusAction button (confirms then calls `UpdateOrganizerStatusAsync`) |
| `BuildReportsPanel` | Programmatically creates the system reports panel and grid (called in constructor) |
| `LoadSystemReportsAsync` | Calls `ReportApiService.GetSystemAsync`; populates `_dgvReports` and a summary label |
| `btnLogout_Click` | Confirms logout, calls `AuthApiService.Logout`, closes the form |

#### `AllEventsForm.cs`

A stub form — the event browsing UI is built into the admin dashboard. `AllEventsForm` currently exists as a placeholder with empty `btnSearch_Click`, `btnReset_Click`, and `dgvAllEvents_CellFormatting` handlers.

---

### 4.4 `Program.cs` (Desktop)

The application entry point.

```
Main()
 1. ApplicationConfiguration.Initialize()          ← sets DPI awareness, visual styles
 2. Read HAHUEVENTS_API_URL env var                ← defaults to "https://localhost:7218/"
 3. new ApiClient(apiBaseUrl)                      ← one shared HttpClient for the app lifetime
 4. Construct all five API services                ← each wraps the same ApiClient
 5. Application.Run(new LoginForm(...))            ← starts the Windows message loop
```

All services are created manually here (no DI container). They share the single `ApiClient` instance so the Bearer token set after login is automatically included in all subsequent requests from every service.

---

## 5. System Flow

### 5.1 Login and role routing

```
User launches Desktop app
    → LoginForm shown
    → Enter username + password → btnLogin_Click
    → AuthApiService.LoginAsync → POST /api/auth/login
    → API: AuthController.Login → AuthService.LoginAsync
        → AuthRepository.GetByUsernameAsync (find user)
        → PasswordHasher.VerifyHashedPassword
        → CreateAuthResponse (build JWT, embed Id/FullName/Username/Role claims)
    → Desktop: ApiClient.SetAccessToken (Bearer token stored)
    → LoginForm.OpenDashboard switches on Role:
        "ORGANIZER"   → OrganizerDashboardForm
        "ADMIN"       → AdminDashboardForm
```

### 5.2 Organizer: creating an event

```
OrganizerDashboardForm → btnCreateEvent_Click
    → OrganizerEventForm modal (enter title, description, date, location, capacity, status)
    → btnSaveEvent_Click validates and sets SavedEvent
    → EventApiService.CreateAsync → POST /api/events (Bearer token attached)
    → API: EventsController.Create → EventService.CreateAsync
        → EventRepository.OrganizerExistsAsync (verify active organizer)
        → ValidateEvent (title, future date, capacity > 0)
        → EventRepository.AddAsync (insert Event, default status = "Draft")
    → Desktop: ShowMyEventsView (reload grid)
```

### 5.3 Organizer: registering a participant

```
OrganizerDashboardForm → btnRegistrations_Click
    → LoadRegistrationEventsAsync (get own events)
    → User picks event in cmbRegistrationEvent
    → btnRegisterParticipant_Click
    → ParticipantRegistrationForm modal (enter name, email, phone)
    → RegistrationApiService.RegisterParticipantAsync
        → POST /api/events/{eventId}/registrations
    → API: RegistrationsController.Register → RegistrationService.RegisterAsync
        → RegistrationRepository.GetEventForOrganizerAsync (ownership check)
        → Check event not Cancelled
        → RegistrationRepository.GetParticipantByEmailAsync (reuse existing participant or create new)
        → RegistrationRepository.RegistrationExistsAsync (duplicate check)
        → RegistrationRepository.GetRegistrationCountAsync (capacity check)
        → RegistrationRepository.AddAsync (insert Registration)
    → Desktop: LoadRegistrationEventsAsync (refresh grid + summary)
```

### 5.4 Organizer: marking attendance

```
OrganizerDashboardForm → btnAttendance_Click
    → LoadAttendanceEventsAsync → LoadAttendanceAsync
    → Grid shows registrations with current AttendanceStatus
    → User selects a row → clicks Present / Absent / Clear
    → SetSelectedAttendance_Click
    → RegistrationApiService.UpdateAttendanceAsync
        → PATCH /api/events/{eventId}/registrations/{id}/attendance
    → API: RegistrationsController.UpdateAttendance → RegistrationService.UpdateAttendanceAsync
        → Ownership check → registration lookup → save new status
    → Desktop: LoadAttendanceAsync (refresh grid)
```

### 5.5 Admin: managing organizers

```
AdminDashboardForm → button3_Click → ShowOrganizersView
    → AdminDashboardApiService.GetOrganizersAsync → GET /api/admin/organizers
    → Grid populated with organizer rows
    → Click "Deactivate" / "Activate" button in row
    → OrganizerGrid_CellContentClick → confirm dialog
    → AdminDashboardApiService.UpdateOrganizerStatusAsync
        → PUT /api/admin/organizers/{id}/status
    → API: AdminController.UpdateOrganizerStatus → AdminDashboardService.UpdateOrganizerStatusAsync
        → Sets User.IsActive, saves
    → Desktop: PopulateOrganizersGrid (refresh)
```

### 5.6 Logout

```
btnLogout_Click (any dashboard)
    → Confirm dialog
    → AuthApiService.Logout → ApiClient.ClearAccessToken
    → Dashboard.Close()
    → LoginForm re-shown (via ShowDialog return in LoginForm.OpenDashboard)
```

---

## 6. File Interaction Map

```
Program.cs (Desktop)
 └── creates ApiClient
      ├── AuthApiService          ←→ AuthController      ←→ AuthService / AuthRepository
      ├── EventApiService         ←→ EventsController    ←→ EventService / EventRepository
      ├── RegistrationApiService  ←→ RegistrationsCtrl   ←→ RegistrationService / RegistrationRepository
      ├── AdminDashboardApiService←→ AdminController     ←→ AdminDashboardService
      └── ReportApiService        ←→ ReportsController   ←→ ReportService / ReportRepository

Forms use Services:
  LoginForm          → AuthApiService, (passes all services to dashboards)
  RegisterForm       → AuthApiService
  OrganizerDashboard → EventApiService, RegistrationApiService, ReportApiService, AuthApiService
    └── OrganizerEventForm       (no service, returns EventDto to caller)
    └── ParticipantRegistrationForm (no service, returns participant fields to caller)
  AdminDashboard     → AdminDashboardApiService, EventApiService, ReportApiService, AuthApiService

API services use Repositories → AppDbContext → SQL Server
  AuthService        → IAuthRepository      → Users table
  EventService       → IEventRepository     → Events + Users tables
  RegistrationService→ IRegistrationRepository → Registrations + Events + Participants tables
  ReportService      → IReportRepository    → Events + Registrations tables (aggregation)
  AdminDashboardService → AppDbContext directly → all tables
  AdminSeeder        → IAuthRepository      → Users table (startup only)
```

---

## 7. Setup and Configuration

### Prerequisites

- .NET 10 SDK
- SQL Server (local or remote)

### API configuration

The API reads all sensitive settings from `appsettings.json` and user secrets. Use `dotnet user-secrets` to set secrets in development:

```bash
cd src/HahuEvents.BusinessApi

# Database
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=HahuEventsDb;Trusted_Connection=True;TrustServerCertificate=True;"

# JWT
dotnet user-secrets set "Jwt:SigningKey" "your-signing-key-at-least-32-characters-long"

# Initial admin account (only needed on first run)
dotnet user-secrets set "AdminSeed:Password" "StrongPassword123!"
```

`appsettings.json` already contains defaults for `Jwt:Issuer` (`HahuEvents`), `Jwt:Audience` (`HahuEvents.Client`), `Jwt:AccessTokenMinutes` (`60`), and `AdminSeed:FullName` / `AdminSeed:Username`.

### Database setup

```bash
dotnet ef database update --project src/HahuEvents.Data --startup-project src/HahuEvents.BusinessApi
```

### Running the API

```bash
dotnet run --project src/HahuEvents.BusinessApi
```

Swagger UI is available at `https://localhost:7218/swagger` in the Development environment.

### Running the Desktop client

The Desktop client reads the API base URL from the `HAHUEVENTS_API_URL` environment variable. If the variable is not set, it defaults to `https://localhost:7218/`.

```bash
dotnet run --project src/HahuEvents.Desktop
```

Or set the variable explicitly:

```powershell
$env:HAHUEVENTS_API_URL = "https://your-api-host/"
dotnet run --project src/HahuEvents.Desktop
```

### User roles

| Role | Created by | Capabilities |
|---|---|---|
| `Organizer` | Self-registration via the Desktop app | Create/edit/delete own events, register participants, mark attendance, view own reports |
| `Administrator` | `AdminSeed` on first API startup | View all events, manage organizer accounts (activate/deactivate), view system-wide reports |


$adminPassword = Read-Host "Choose admin password"
dotnet user-secrets set "AdminSeed:Password" $adminPassword --project src\HahuEvents.BusinessApi
Remove-Variable adminPassword
 
 dotnet user-secrets init --project src\HahuEvents.BusinessApi

$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:SigningKey" $key --project src\HahuEvents.BusinessApi
