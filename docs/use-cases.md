# MediCare use cases

Actors: Patient, Doctor, Admin. Times are Africa/Cairo; the 2 hour rule
applies to cancel and reschedule.

## Patient

### Register and log in
- Preconditions: none.
- Main flow: the patient opens Register, enters name, email, password, and
  role Patient; the account is created and a Patient profile row is made.
  Login accepts email and password; Logout signs out.
- Alternate flow: an invalid role (for example Admin) is rejected; a wrong
  password fails login with "Invalid login attempt."

### Browse doctors and book
- Preconditions: signed in as Patient (booking); browsing is anonymous.
- Main flow: the patient opens Doctors, filters by specialization, location,
  or availability day, opens a doctor profile, picks a free slot on the
  calendar, and confirms. The appointment is created as Pending.
- Alternate flows: an unapproved doctor never appears; a slot outside
  working hours, on a vacation day, in the past, or already booked is
  rejected with a clear message; two patients cannot take the same slot.

### Cancel or reschedule
- Preconditions: signed in as the owning patient; the appointment is Pending
  or Confirmed.
- Main flow: the patient cancels (optionally with a reason) or picks a new
  slot from My appointments.
- Alternate flow: within 2 hours of the start time the change is rejected;
  another patient's appointment cannot be changed.

### View history, records, and prescriptions
- Preconditions: signed in as Patient.
- Main flow: the profile page shows appointment history, medical records
  with downloadable files, and prescriptions with a print view.
- Alternate flow: another patient's data returns 403/404.

## Doctor

### Register and wait for approval
- Preconditions: none.
- Main flow: the doctor registers; the account is created with
  IsApproved=false and a "pending approval" message is shown. An admin
  approves the account, after which the doctor appears in listings and can
  use the dashboard.
- Alternate flow: until approval the doctor cannot receive bookings.

### Set working hours and vacations
- Preconditions: signed in as an approved Doctor.
- Main flow: the doctor adds hours (day, start, end, slot length) and
  vacation days from the Schedule page.
- Alternate flows: end before start, or hours overlapping existing hours
  for the same day, are rejected; overlapping vacations are rejected.

### Confirm or reject requests
- Preconditions: signed in as the owning doctor; the appointment is Pending.
- Main flow: the doctor confirms (status becomes Confirmed) or rejects
  (status becomes Cancelled with a reason). The patient is notified.
- Alternate flow: another doctor's appointment cannot be changed.

### Write a visit record and a prescription
- Preconditions: signed in as the treating doctor; the visit is Confirmed
  (or Completed).
- Main flow: the doctor writes diagnosis, symptoms, treatment, and notes,
  attaches PDF/JPG/PNG files up to 10 MB, and issues a prescription with
  medication lines. The patient can view and print it.
- Alternate flow: an invalid file type or an oversized file is rejected and
  not stored; only the treating doctor can edit.

## Admin

### Approve doctors
- Preconditions: signed in as Admin.
- Main flow: the admin opens Admin/Doctors, approves or rejects a pending
  doctor. Approved doctors appear in listings and can use the dashboard.
- Alternate flow: non-admins get 403 on every /Admin route.

### Manage patients, specializations, and settings
- Preconditions: signed in as Admin.
- Main flow: the admin lists and searches patients, deactivates one,
  creates/edits/deletes specializations, and edits the single ClinicSettings
  row (name, address, default slot length).

### Reports
- Preconditions: signed in as Admin.
- Main flow: the admin opens Reports, sees appointments per doctor, monthly
  trend, and share by specialization, and exports PDF or Excel.
- Note: reports are counts (and optional recorded cash fees), never online
  revenue; there is no payment gateway.
