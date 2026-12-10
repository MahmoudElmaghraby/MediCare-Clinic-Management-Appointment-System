# MediCare

Clinic management and appointment booking system. Patients book appointments online, doctors manage their day and confirm bookings, and admins run the clinic. DEPI Project 2 graduation project, live at https://medicare-eg.runasp.net.

## Project Idea

Clinics still take bookings by phone and paper, so patients wait, doctors lose track of their day, and admins have no single view. MediCare puts the whole flow online in one place: a patient picks a doctor and a free slot, the doctor confirms, the patient gets an email confirmation and one reminder 24 hours before, and after the visit the doctor records the visit and writes a prescription. Admins approve doctors and follow the clinic from one dashboard.

## Live Demo

Live site: https://medicare-eg.runasp.net

## Team Members

- Mahmoud Elmaghraby, Team Leader
- Ahmed Elsayed
- Ehab
- Peter Rafek
- Salem Sobhy
- Hady Mohamed

## Instructor

Amr Osama

## Work Plan

| Phase | Epic | What was delivered |
| --- | --- | --- |
| 1 | Project Setup and User Management | N-tier skeleton, ASP.NET Identity roles (Patient, Doctor, Admin), login and registration |
| 2 | Appointment System and Doctor Dashboard | Booking with FullCalendar, slot generation, doctor confirm and reject, doctor dashboard |
| 3 | Medical Records, Prescriptions and Notifications | Medical records with file uploads, prescriptions, SignalR in-app notifications, Gmail SMTP email confirmations, 24-hour reminders |
| 4 | Admin Dashboard, Analytics and Deployment | Admin dashboard and reports (PDF and Excel), regression checks, live deployment on MonsterASP |

## Roles and Responsibilities

- Mahmoud Elmaghraby (Team Leader): N-tier structure and Identity, booking service, medical records and uploads, admin dashboard, project coordination.
- Ahmed Elsayed: ERD and entities, SignalR notifications, prescriptions, reporting (PDF and Excel).
- Ehab: generic repository and unit of work, doctor hours and vacations, confirm and reject flow, notifications and reminders, deployment and CI/CD.
- Peter Rafek: layout and doctor listing, FullCalendar booking UI and doctor dashboard, patient profile, charts, dark mode, responsive design.
- Salem Sobhy: test plan and xUnit setup, booking tests, integration tests, regression and accessibility checks.
- Hady Mohamed: requirements, Jira and GitHub conventions, architecture and use-case docs, user manual, final docs and presentation.

## KPIs

- Zero double bookings: a slot can only be booked once, guarded at the service, database, and transaction layers.
- Confirmation email on every doctor confirmation: verified live, the patient gets one email the moment the doctor confirms.
- One reminder, 24 hours before: each appointment gets exactly one reminder, never more.
- Live demo data: 6 demo doctors, 8 demo patients, 30 schedules, 10 sample appointments, all working on the live site.

## Project Files

```text
MediCare.sln
src/
  MediCare.Web/          MVC site (controllers, views, wwwroot)
  MediCare.Services/     business logic (interfaces and implementations)
  MediCare.Data/         EF Core, repositories, unit of work, migrations
tests/
  MediCare.Tests/        xUnit
docs/                    architecture, ERD, user manual, setup guide,
                         use cases, free hosting, presentation outline
.github/
  workflows/ci.yml       build and test on every push and pull request
```

Key documents:

- [Setup guide](docs/setup-guide.md)
- [User manual](docs/user-manual.md)
- [Architecture](docs/architecture.md)
- [Use cases](docs/use-cases.md)
- [ERD](docs/erd.md)
- [Free hosting (MonsterASP)](docs/free-hosting.md)
- [Regression checklist](docs/regression-checklist.md)
- [Presentation outline](docs/presentation-outline.md), 10-minute demo plan

## Stack

- ASP.NET Core MVC on .NET 8 (LTS)
- Entity Framework Core with SQL Server
- ASP.NET Identity roles: Patient, Doctor, Admin
- SignalR for in-app notifications
- Gmail SMTP for email notifications (email only, no SMS)
- FullCalendar.js for booking, Chart.js for admin charts
- UI: Bootstrap 5.3.3, dark mode toggle
- Live deployment: MonsterASP.NET free tier, https://medicare-eg.runasp.net

## Architecture

N-tier. The web project depends on services, and services depend on data. The Arabic team guide is [docs/project-guide-ar.md](docs/project-guide-ar.md).

```text
Browser (Razor, Bootstrap 5) calls MediCare.Web
MediCare.Web calls MediCare.Services
MediCare.Services calls MediCare.Data
MediCare.Data calls SQL Server
```

Controllers use service interfaces, never DbContext. Repositories never call SaveChanges. Times are stored in UTC and shown in Africa/Cairo.

## Run locally

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). `global.json` asks for the 8.0 feature band.

```bash
dotnet restore MediCare.sln
dotnet build MediCare.sln
dotnet test MediCare.sln
dotnet run --project src/MediCare.Web --launch-profile http
```

Open `http://localhost:5067`. The HTTPS profile is in `src/MediCare.Web/Properties/launchSettings.json`. Apply the migration when the database is installed:

```bash
dotnet ef database update --project src/MediCare.Data --startup-project src/MediCare.Web
```

Keep real passwords in [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets), not in Git.
