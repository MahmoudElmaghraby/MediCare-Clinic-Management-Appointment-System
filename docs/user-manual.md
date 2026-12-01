# MediCare user manual — part 1 (Patient and Doctor flows)

## Getting started

Open the MediCare site in a browser (desktop or mobile). The home page
shows the clinic name and a Doctors link. Times on the site are Cairo time.

## Patient

### Register
1. Click **Register** in the top bar.
2. Enter your full name, email, and a password (at least 6 characters,
   with a digit, an uppercase and a lowercase letter, and a symbol).
3. Choose the **Patient** role and submit. You are signed in right away.

### Log in and log out
- Click **Login**, enter your email and password, and tick **Remember me**
  if you want to stay signed in on this device.
- Click **Logout** in the top bar to sign out.

### Find a doctor and book
1. Click **Doctors**. Filter by specialization, location, or the day the
   doctor is available.
2. Open a doctor's profile. The calendar shows free slots (green) for the
   coming weeks.
3. Click a free slot, add optional notes, and confirm. The appointment is
   created as **Pending** and the doctor is notified. The doctor confirms
   or rejects it; you are notified either way.
4. You cannot book a slot in the past, outside the doctor's working hours,
   on a vacation day, or a slot another patient already took.

### Cancel or reschedule
1. Open **My appointments** (or the Appointments tab on your profile).
2. Cancel, or pick a new date and time and click **Reschedule**.
3. Cancellation and rescheduling are only allowed up to **2 hours before**
   the appointment starts. After that, contact the clinic.

### My profile
Click **Profile** in the top bar. Four tabs:
- **Appointments** — upcoming and past appointments with status badges.
- **Medical records** — visit records written by your doctors. Open one to
  see the diagnosis and download attached files (PDF or images).
- **Prescriptions** — prescriptions from your visits, newest first. Open
  one and click **Print** for a print-friendly copy.
- **Personal info** — edit your name, date of birth, phone, address, and
  gender, and choose how the clinic contacts you: SMS, Email, Both, or
  None. In-app notifications still appear while you are signed in.

### Notifications
- A bell badge in the top bar counts new notifications; a toast appears
  when one arrives while you are on the site.
- A reminder is sent 24 hours before a confirmed appointment, once only,
  on the channels you chose in your profile.

## Doctor

### Register and approval
1. Click **Register**, enter your details, and choose the **Doctor** role.
2. Your account stays **pending** until an admin approves it. Until then
   you cannot appear in the doctor list, receive bookings, or open the
   dashboard. The site tells you the account is waiting for approval.

### Set working hours and vacations
1. After approval, open **Schedule** from the top bar.
2. Under **Working hours**, add a day, start and end time, and slot length
   (for example Monday 09:00–13:00, 30 minutes). Hours that overlap
   existing hours for the same day are rejected.
3. Under **Vacations**, add a start and end date and an optional reason.
   Patients cannot book on vacation days.

### Doctor dashboard
Open **Dashboard** from the top bar:
- **Daily** shows today's appointments with patient names and notes.
  **Weekly** shows the whole week. Use the Previous/Next day buttons to
  move between days.
- A **Pending** appointment has **Confirm** and **Reject** buttons.
  Confirming notifies the patient; rejecting cancels the appointment with
  an optional reason and also notifies the patient.
- A **Confirmed** appointment has **Write record** and **Prescribe**.

### Write a medical record
1. From the dashboard, click **Write record** on a confirmed appointment.
2. Enter the diagnosis (required), symptoms, treatment, and notes.
3. Attach files if needed: PDF, JPG, or PNG, up to 10 MB each. Other
   file types and larger files are rejected and are not stored.
4. Save. The patient can then view the record and download the files.

### Issue a prescription
1. From the dashboard, click **Prescribe** on a confirmed appointment.
2. Add medication rows (medication, dosage, frequency, duration, and
   optional instructions). Use **Add medication** for more rows.
3. Issue. The patient sees the prescription on their profile and can
   print it. One appointment has at most one prescription.

## Admin flows

### Sign in as admin
In Development, sign in with `admin@medicare.local` and the password from
the `Seed:AdminPassword` user secret (default `Admin123!`). The Admin
menu appears in the top bar.

### Approve doctors
1. Open **Admin → Doctors**.
2. Doctors waiting for approval show a "Pending approval" badge.
3. Click **Approve** to let the doctor appear in the list, receive
   bookings, and open the dashboard. Click **Reject** to keep the account
   inactive.

### Manage patients
1. Open **Admin → Patients**.
2. Search by name or email.
3. Click **Deactivate** to block a patient account, **Activate** to
   restore it.

### Specializations
1. Open **Admin → Specializations**.
2. Add a name and optional description and click **Add specialization**.
3. Use **Edit** to rename one. Use **Delete** to remove one — a
   specialization that doctors use cannot be deleted.

### Clinic settings
Open **Admin → Settings** and edit the clinic name, address, phone,
email, and default slot length (minutes).

### Appointments
1. Open **Admin → Appointments**.
2. Filter by doctor, status, and date range. Results are paged (20 per
   page). Dates are Cairo dates.

### Reports
1. Open **Admin → Reports**.
2. Charts show appointments per doctor, by specialization, the monthly
   trend, and new patients per month, plus the count of cancelled
   appointments.
3. Click **Download PDF** or **Download Excel** for the same numbers in a
   file.

### Non-admins
Patients and doctors who open an admin page (for example
`/Admin/Doctors`) get a 403 error. Admin pages are also hidden from the
menu for non-admins.
