# MediCare ERD

Entity-relationship diagram for the domain model (SCRUM-10). Times are
stored in UTC; business rules are evaluated in Africa/Cairo.

```mermaid
erDiagram
    AspNetUsers ||--o| Doctor : "has profile"
    AspNetUsers ||--o| Patient : "has profile"
    Specialization ||--o{ Doctor : "has"
    Doctor ||--o{ DoctorSchedule : "works"
    Doctor ||--o{ DoctorVacation : "takes"
    Doctor ||--o{ Appointment : "receives"
    Patient ||--o{ Appointment : "books"
    Appointment ||--o| MedicalRecord : "has visit record"
    Appointment ||--o| Prescription : "has prescription"
    MedicalRecord ||--o{ MedicalFile : "attaches"
    Prescription ||--o{ PrescriptionItem : "lists"
    Appointment ||--o{ NotificationReceipt : "notifies about"
    ClinicSettings ||--|| ClinicSettings : "single row"
```

## Tables

| Table | Key fields |
|---|---|
| AspNetUsers (Identity) | Id, Email, FullName, DateOfBirth, CreatedAt, NotificationPreference |
| Specializations | Id, Name (unique), Description |
| Doctors | Id, UserId (unique), SpecializationId (nullable), Bio, Location, PhotoPath, ConsultationFee, IsApproved, IsActive, CreatedAt |
| Patients | Id, UserId (unique), Address, Gender, IsActive |
| Appointments | Id, DoctorId, PatientId, StartAt, EndAt, Status (Pending/Confirmed/Completed/Cancelled/NoShow), Notes, CancelledAt, CancellationReason, CashFee, CreatedAt, UpdatedAt |
| DoctorSchedules | Id, DoctorId, DayOfWeek, StartTime, EndTime, SlotDurationMinutes |
| DoctorVacations | Id, DoctorId, StartDate, EndDate, Reason |
| MedicalRecords | Id, AppointmentId (unique), DoctorId, PatientId, Diagnosis, Symptoms, Treatment, Notes, CreatedAt, UpdatedAt |
| MedicalFiles | Id, MedicalRecordId, OriginalFileName, StoredPath, ContentType, SizeBytes, UploadedAt |
| Prescriptions | Id, AppointmentId (unique), PatientId, DoctorId, IssuedAt, Notes |
| PrescriptionItems | Id, PrescriptionId, MedicationName, Dosage, Frequency, Duration, Instructions |
| ClinicSettings | Id, Name, Address, DefaultSlotLengthMinutes, Phone, Email |
| NotificationReceipts | Id, AppointmentId, Type, Channel, SentAt, Success, Error |

## Rules the diagram encodes

- One ApplicationUser has at most one Doctor row and at most one Patient row.
- A doctor appears in listings only when IsApproved and IsActive.
- An appointment has at most one medical record and at most one prescription.
- Double booking is prevented by the service overlap check plus a filtered
  unique index on (DoctorId, StartAt) for non-cancelled appointments.
- Files are stored outside wwwroot; only metadata lives in MedicalFiles.
