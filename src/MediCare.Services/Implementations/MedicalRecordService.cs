using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Medical record use cases. Talks to the database only through
/// <see cref="IUnitOfWork"/>. File contents are stored by the controller;
/// this service only validates and stores file metadata.
/// </summary>
public class MedicalRecordService : IMedicalRecordService
{
    public const long MaxFileBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];

    private static readonly string[] AllowedContentTypes =
        ["application/pdf", "image/jpeg", "image/png"];

    private readonly IUnitOfWork _unitOfWork;

    public MedicalRecordService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MedicalRecord> CreateAsync(
        string doctorUserId,
        int appointmentId,
        string diagnosis,
        string? symptoms,
        string? treatment,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(diagnosis))
        {
            throw new ArgumentException("A diagnosis is required.", nameof(diagnosis));
        }

        var appointment = await GetOwnedAppointmentAsync(doctorUserId, appointmentId);

        if (appointment.Status != AppointmentStatus.Confirmed
            && appointment.Status != AppointmentStatus.Completed)
        {
            throw new InvalidOperationException(
                "A medical record can only be written for a confirmed or completed visit.");
        }

        var existing = await _unitOfWork.MedicalRecords.GetByAppointmentIdAsync(appointmentId);
        if (existing is not null)
        {
            throw new InvalidOperationException("This appointment already has a medical record.");
        }

        var record = new MedicalRecord
        {
            AppointmentId = appointmentId,
            DoctorId = appointment.DoctorId,
            PatientId = appointment.PatientId,
            Diagnosis = diagnosis.Trim(),
            Symptoms = symptoms,
            Treatment = treatment,
            Notes = notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.MedicalRecords.AddAsync(record);
        await _unitOfWork.SaveChangesAsync();
        return record;
    }

    public Task<MedicalRecord?> GetByAppointmentIdAsync(int appointmentId)
    {
        return _unitOfWork.MedicalRecords.GetByAppointmentIdAsync(appointmentId);
    }

    public async Task<List<MedicalRecord>> ListForPatientUserAsync(string patientUserId)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId);
        if (patient is null)
        {
            return new List<MedicalRecord>();
        }

        return await _unitOfWork.MedicalRecords.ListForPatientAsync(patient.Id);
    }

    public async Task<MedicalRecord?> GetForPatientAsync(int recordId, string patientUserId)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId);
        if (patient is null)
        {
            return null;
        }

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(recordId);
        if (record is null || record.PatientId != patient.Id)
        {
            return null;
        }

        return record;
    }

    public async Task<MedicalRecord?> GetForDoctorAsync(int recordId, string doctorUserId)
    {
        var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId);
        if (doctor is null)
        {
            return null;
        }

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(recordId);
        if (record is null || record.DoctorId != doctor.Id)
        {
            return null;
        }

        return record;
    }

    public async Task<MedicalFile> AddFileAsync(
        string doctorUserId,
        int recordId,
        string originalFileName,
        string contentType,
        long sizeBytes,
        string storedPath)
    {
        ValidateFile(originalFileName, contentType, sizeBytes);

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(recordId)
            ?? throw new InvalidOperationException("Medical record not found.");
        var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId)
            ?? throw new UnauthorizedAccessException("Doctor profile not found.");
        if (record.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the treating doctor can attach files.");
        }

        var file = new MedicalFile
        {
            MedicalRecordId = recordId,
            OriginalFileName = originalFileName,
            StoredPath = storedPath,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            UploadedAt = DateTime.UtcNow
        };

        await _unitOfWork.MedicalFiles.AddAsync(file);
        await _unitOfWork.SaveChangesAsync();
        return file;
    }

    public async Task<MedicalFile?> GetFileForPatientAsync(int fileId, string patientUserId)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId);
        if (patient is null)
        {
            return null;
        }

        var file = await _unitOfWork.MedicalFiles.GetByIdAsync(fileId);
        if (file is null)
        {
            return null;
        }

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(file.MedicalRecordId);
        if (record is null || record.PatientId != patient.Id)
        {
            return null;
        }

        return file;
    }

    public async Task<MedicalFile?> GetFileForDoctorAsync(int fileId, string doctorUserId)
    {
        var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId);
        if (doctor is null)
        {
            return null;
        }

        var file = await _unitOfWork.MedicalFiles.GetByIdAsync(fileId);
        if (file is null)
        {
            return null;
        }

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(file.MedicalRecordId);
        if (record is null || record.DoctorId != doctor.Id)
        {
            return null;
        }

        return file;
    }

    public static void ValidateFile(string originalFileName, string contentType, long sizeBytes)
    {
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Only PDF, JPG, JPEG, and PNG files are allowed.");
        }

        if (!AllowedContentTypes.Contains(contentType.ToLowerInvariant()))
        {
            throw new InvalidOperationException("Only PDF, JPG, JPEG, and PNG files are allowed.");
        }

        if (sizeBytes > MaxFileBytes)
        {
            throw new InvalidOperationException("Files must be 10 MB or smaller.");
        }
    }

    private async Task<Appointment> GetOwnedAppointmentAsync(string doctorUserId, int appointmentId)
    {
        var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId)
            ?? throw new UnauthorizedAccessException("Doctor profile not found.");
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("Appointment not found.");
        if (appointment.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the treating doctor can write this record.");
        }

        return appointment;
    }
}
