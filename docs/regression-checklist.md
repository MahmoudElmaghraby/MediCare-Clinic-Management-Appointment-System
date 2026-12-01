# Regression checklist

Run this end to end before a demo or a merge to `main`. All steps assume a
fresh database (`dotnet ef database update` after deleting the LocalDB
database, or a fresh InMemory run for the automated tests).

## Automated

- [ ] `dotnet build MediCare.sln -c Release` — 0 warnings, 0 errors.
- [ ] `dotnet test MediCare.sln -c Release` — all tests green.
      (On Linux this VM the vstest testhost hangs; run the suite on a
      Windows dev machine or in CI.)

## Auth

- [ ] Register as Patient succeeds and signs the user in.
- [ ] Register as Doctor succeeds but the account is pending approval.
- [ ] Register rejects the Admin role (not offered on the form).
- [ ] Login with a wrong password fails; login with the right one succeeds.
- [ ] Logout clears the session.
- [ ] A signed-out user opening `/Doctor/Dashboard` is redirected to login.
- [ ] A Patient opening an admin page (`/Admin/Doctors`) gets 403.
- [ ] A Doctor opening an admin page gets 403.
- [ ] The seeded admin (`admin@medicare.local`) can log in in Development.

## Doctors

- [ ] `/Doctors` lists only approved, active doctors.
- [ ] Filters by specialization, location, and availability day work and combine.
- [ ] A pending doctor does not appear in the list.
- [ ] Doctor profile shows the FullCalendar with free slots.

## Booking

- [ ] Booking a free slot creates a Pending appointment and notifies the doctor.
- [ ] Booking the same slot twice is impossible (second booking fails).
- [ ] Booking outside working hours, on a vacation day, or in the past fails.
- [ ] Doctor confirms a Pending appointment; patient is notified.
- [ ] Doctor rejects a Pending appointment; patient is notified.
- [ ] Patient cancels more than 2 hours before the start — succeeds.
- [ ] Patient cancels less than 2 hours before the start — rejected.
- [ ] Patient reschedules to a free slot — succeeds, old slot is freed.
- [ ] Doctor dashboard daily/weekly tabs show the right appointments.

## Records and prescriptions

- [ ] Doctor writes a record for a Confirmed appointment; patient sees it.
- [ ] A patient cannot open another patient's record (403 or redirect).
- [ ] Uploading a `.exe` or a file over 10 MB is rejected and nothing is stored.
- [ ] Uploading a PDF works and the patient can download it.
- [ ] Doctor issues a prescription; patient sees it and can print it.
- [ ] A second prescription for the same appointment is rejected.

## Notifications

- [ ] A notification toast appears and the navbar badge counts it.
- [ ] Preference None: only in-app notifications arrive.
- [ ] Preference SMS/Email/Both: the matching channels are attempted and a
      receipt is recorded per channel.
- [ ] The 24-hour reminder is sent once only for a Confirmed appointment.

## Admin

- [ ] Admin approves a pending doctor; the doctor appears in `/Doctors`.
- [ ] Admin rejects a doctor; the doctor stays hidden.
- [ ] Admin searches patients by name and email.
- [ ] Admin deactivates a patient and reactivates them.
- [ ] Admin creates, edits, and deletes a specialization; deleting one in
      use by a doctor is rejected.
- [ ] Admin edits clinic settings; validation rejects a blank name.
- [ ] Admin appointments list filters by doctor, status, and date, and
      paging works.
- [ ] Reports page shows charts; PDF and Excel downloads open correctly.

## UI

- [ ] Dark/light toggle switches the theme and the choice survives reload.
- [ ] Pages are usable at 360 px wide (mobile) and 1280 px wide (desktop).
- [ ] Every form field has a visible label.

## Known limitations (not bugs)

- `dotnet test` hangs on this Linux VM (vstest testhost never starts);
  the suite is verified via `dotnet build` plus the console harness.
- `dotnet ef database update` against LocalDB cannot run on Linux.
- Real Twilio SMS / SendGrid email are not called without real credentials.
- Azure deployment is documented only; nothing is deployed.
