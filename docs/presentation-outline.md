# MediCare — presentation outline

10-minute demo for the DEPI graduation review. One speaker presents,
one drives the demo.

## 1. The problem (1 minute)

- Clinics still book appointments by phone and paper. Patients wait,
  double bookings happen, and visit history lives in folders.
- MediCare is one clinic's booking and records system: patients book
  online, doctors manage their day, admins run the clinic.

## 2. What we built (2 minutes)

- Roles: Patient, Doctor, Admin, with ASP.NET Identity.
- Patient: register, find a doctor, book on a calendar, cancel or
  reschedule up to 2 hours before, view records and prescriptions.
- Doctor: approval by admin, working hours and vacations, daily/weekly
  dashboard, confirm/reject, medical records with file upload,
  prescriptions with a print view.
- Admin: approve doctors, manage patients and specializations, clinic
  settings, filtered appointments, reports with charts and PDF/Excel.
- Notifications: in-app (SignalR), email via Gmail SMTP (free, no card),
  24-hour reminder sent once. No SMS: Twilio free trials are blocked
  in Egypt.

## 3. Architecture (2 minutes)

- N-tier: Web → Services → Data, EF Core + SQL Server, .NET 8.
- Rules live in services, not controllers: the 2-hour window, Cairo
  time, double-booking guard (service check + database constraint +
  serializable transaction).
- Show the ERD (`docs/erd.md`) and the layer diagram
  (`docs/architecture.md`).

## 4. Live demo (4 minutes)

1. Patient registers, finds a cardiologist, books a slot on the calendar.
2. Doctor dashboard: confirm the appointment.
3. Doctor writes a medical record with a PDF and issues a prescription.
4. Patient profile: record and prescription appear; print the prescription.
5. Admin: approve a new doctor, open Reports, download the PDF.
6. Toggle dark mode.

## 5. Testing and deployment (1 minute)

- xUnit suite: unit tests per service plus integration tests with
  WebApplicationFactory; CI on GitHub Actions.
- Deployment: live on MonsterASP free tier (no card) — .NET 8, 1 GB
  SQL Server, HTTPS — at https://medicare-eg.runasp.net
  (`docs/free-hosting.md`).

## 6. What we would do next

- Azure Blob Storage for uploaded files (today: local `App_Data/uploads`).
- Online payment for paid visits (today: pay at the clinic).
- Doctor rating and patient feedback.
