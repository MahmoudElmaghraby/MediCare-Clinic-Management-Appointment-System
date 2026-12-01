# MediCare architecture

N-Tier ASP.NET Core MVC app on .NET 8. One clinic, three roles
(Patient, Doctor, Admin), SQL Server with EF Core, ASP.NET Identity.

```mermaid
flowchart LR
    Browser["Browser (Razor, Bootstrap 5, FullCalendar.js, Chart.js)"] --> Web["MediCare.Web\nMVC, SignalR hub"]
    Web --> Services["MediCare.Services\nbusiness rules"]
    Services --> Data["MediCare.Data\nEF Core, Identity, repositories"]
    Data --> SQL["SQL Server (LocalDB in Development)"]
    Services --> Twilio["Twilio SMS"]
    Services --> SendGrid["SendGrid email"]
    Web --> SignalR["SignalR /hubs/notifications"]
```

## Layer rules

- `MediCare.Web` references `MediCare.Services` only. It never references
  `MediCare.Data` and never touches `ApplicationDbContext`.
- `MediCare.Services` references `MediCare.Data`. Controllers depend on
  service interfaces, never on repositories or the context.
- Domain services use `IUnitOfWork`, never the context directly.
- Repositories do not call `SaveChanges`; the unit of work saves so several
  changes commit together.
- Identity (register, login, logout, roles) uses `UserManager`,
  `SignInManager`, and `RoleManager` inside `AccountService`. Identity users
  are not wrapped in `IRepository<T>`.

## Patterns and where they are used

| Pattern | Where |
|---|---|
| Repository (`IRepository<T>`, specific repos) | `MediCare.Data/Repositories`, one class per aggregate with custom queries |
| Unit of Work (`IUnitOfWork`) | Groups all repositories; `SaveChangesAsync`; serializable transactions for booking |
| Factory | `SpecializationFactory`, `AppointmentFactory` (Pending default, computed end time), `NotificationFactory` (sender per channel) |
| Dependency Injection | `AddMediCareServices` / `AddMediCareData`; services Scoped, factories Singleton |
| MVC | Razor views, ViewModels with DataAnnotations, tag helpers, anti-forgery on every POST |

## New-feature checklist (copy the Specialization path)

Entity, Fluent configuration, DbSet, repository interface + class,
`IUnitOfWork` property, optional factory, service interface + class, DI
registration, migration, tests, then controller and view.

## Cross-cutting concerns

- Authentication: ASP.NET Identity, roles Patient/Doctor/Admin. Admin is
  never offered on the public register form; a Development-only admin is
  seeded (`admin@medicare.local`, password from user secrets
  `Seed:AdminPassword`).
- Authorization: `[Authorize(Roles="...")]` on controllers; doctors also need
  `IsApproved` before listings, bookings, or the dashboard.
- Real-time notifications: SignalR hub at `/hubs/notifications`, sent with
  `Clients.User(userId)`; the browser shows a Bootstrap toast and a navbar
  badge. SMS goes through Twilio, email through SendGrid; keys live in user
  secrets or App Service configuration, never in Git.
- Files: PDF/JPG/JPEG/PNG only, max 10 MB, stored outside wwwroot
  (`App_Data/uploads` locally, Azure Blob later); only metadata is in the
  database.
- Time: stored in UTC; business rules (2 hour cancel window, "today",
  working hours) are evaluated in Africa/Cairo.
- Concurrency: booking checks overlap in the service, runs in a serializable
  transaction on SQL Server, and is backed by a filtered unique index on
  (DoctorId, StartAt) for non-cancelled appointments.

## Configuration keys (placeholders only)

`ConnectionStrings:DefaultConnection`, `Twilio:AccountSid`,
`Twilio:AuthToken`, `Twilio:FromNumber`, `SendGrid:ApiKey`,
`SendGrid:FromEmail`, `SendGrid:FromName`, `Azure:SignalR:ConnectionString`,
`Azure:Blob:ConnectionString`, `FileStorage:RootPath`, `Seed:AdminPassword`.
