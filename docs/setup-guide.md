# Setup guide

## Prerequisites

- .NET 8 SDK (8.0.x). Download from https://dotnet.microsoft.com/download
  or install with the Microsoft script (see below).
- SQL Server LocalDB (Windows) for the local database. On Linux/macOS use
  SQL Server in Docker instead — see "Database on Linux/macOS".
- Git.

Install the SDK on Linux without root:

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 8.0 --install-dir ~/dotnet8
export DOTNET_ROOT=~/dotnet8
export PATH=$HOME/dotnet8:$PATH
dotnet --version   # 8.0.x
```

## Clone and run

```bash
git clone https://github.com/MahmoudElmaghraby/MediCare-Clinic-Management-Appointment-System.git
cd MediCare-Clinic-Management-Appointment-System
git checkout develop   # or the feature branch you are working on
dotnet restore MediCare.sln
```

## Database (Windows, LocalDB)

```bash
dotnet tool install --global dotnet-ef --version 8.0.31
dotnet ef database update --project src/MediCare.Data --startup-project src/MediCare.Web
```

This creates the `MediCareDb` database on `(localdb)\MSSQLLocalDB`, applies
all migrations, and seeds the six specializations and clinic settings.

## Database on Linux/macOS

LocalDB is Windows-only. Run SQL Server in Docker:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Then point the connection string at it (see below) and run
`dotnet ef database update`.

## Configuration

`src/MediCare.Web/appsettings.json` holds the defaults. Override secrets
per developer with user secrets (never commit them):

```bash
cd src/MediCare.Web
dotnet user-secrets set "Seed:AdminPassword" "Admin123!"
dotnet user-secrets set "Twilio:AccountSid" "<from the Twilio console>"
dotnet user-secrets set "Twilio:AuthToken" "<from the Twilio console>"
dotnet user-secrets set "Twilio:FromNumber" "<your Twilio number>"
dotnet user-secrets set "SendGrid:ApiKey" "<from SendGrid>"
dotnet user-secrets set "SendGrid:FromEmail" "clinic@example.com"
```

To change the database, set `ConnectionStrings:DefaultConnection` in
`appsettings.json` (local development) or in the environment (servers).
Uploaded files go to `App_Data/uploads` under the web project folder
(outside `wwwroot`); override with `FileStorage:RootPath`.

## Run

```bash
dotnet run --project src/MediCare.Web
```

Open https://localhost:5001 (the exact port is printed in the console).

In Development, the admin account `admin@medicare.local` is seeded with
the password from `Seed:AdminPassword` (default `Admin123!` if the secret
is not set — change it on a shared machine). The seed only runs when
`ASPNETCORE_ENVIRONMENT` is `Development`.

## Demo data (Development only)

On startup in Development, `DemoSeeder` adds sample data so the site
looks live on a fresh database. It is idempotent and never runs in
Production. All demo accounts use the password `Demo123!`.

- Doctors (approved, with Sunday–Thursday 09:00–17:00 schedules):
  `doctor.ahmed@medicare.local` (Cardiology),
  `doctor.sara@medicare.local` (Dermatology),
  `doctor.omar@medicare.local` (Pediatrics),
  `doctor.mona@medicare.local` (General Medicine),
  `doctor.karim@medicare.local` (Orthopedics),
  `doctor.laila@medicare.local` (Neurology).
  One more doctor, `doctor.youssef@medicare.local`, is seeded
  unapproved so the Admin approve flow has something to show.
- Patients: `patient.mostafa@`, `patient.nour@`, `patient.karim@`,
  `patient.salma@`, `patient.omar@`, `patient.habiba@`,
  `patient.ahmed@`, `patient.mariam@medicare.local`.
- Appointments: 10 sample visits — upcoming Confirmed/Pending,
  past Completed/NoShow, and one Cancelled — so the doctor dashboard,
  patient history, and admin reports are not empty.

## Build and test

```bash
dotnet build MediCare.sln -c Release
dotnet test MediCare.sln -c Release
```

Tests use EF Core InMemory and do not touch the database. Note: on some
Linux VMs the vstest testhost hangs; if `dotnet test` never finishes,
run the suite on a Windows machine or in CI (`.github/workflows/ci.yml`).

## Migrations

After changing an entity or its Fluent configuration:

```bash
dotnet ef migrations add <Name> --project src/MediCare.Data --startup-project src/MediCare.Web
dotnet ef database update --project src/MediCare.Data --startup-project src/MediCare.Web
```

## Troubleshooting

| Problem | Fix |
|---|---|
| `dotnet` not found | Export `DOTNET_ROOT` and `PATH` as above, or restart the shell. |
| LocalDB not found | You are not on Windows — use the Docker SQL Server above. |
| Login fails for the seeded admin | Check `ASPNETCORE_ENVIRONMENT=Development` and the `Seed:AdminPassword` secret. |
| `dotnet test` hangs | Known Linux VM issue; run tests on Windows or in CI. |
| Upload rejected | Only PDF/JPG/JPEG/PNG, max 10 MB. |
