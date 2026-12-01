using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// Visit records and their attached files. Only the treating doctor can
/// create or edit; patients can only view and download their own.
/// </summary>
public interface IMedicalRecordService
{
    Task<MedicalRecord> CreateAsync(
        string doctorUserId,
        int appointmentId,
        string diagnosis,
        string? symptoms,
        string? treatment,
        string? notes);

    Task<MedicalRecord?> GetByAppointmentIdAsync(int appointmentId);

    Task<List<MedicalRecord>> ListForPatientUserAsync(string patientUserId);

    Task<MedicalRecord?> GetForPatientAsync(int recordId, string patientUserId);

    Task<MedicalRecord?> GetForDoctorAsync(int recordId, string doctorUserId);

    Task<MedicalFile> AddFileAsync(
        string doctorUserId,
        int recordId,
        string originalFileName,
        string contentType,
        long sizeBytes,
        string storedPath);

    Task<MedicalFile?> GetFileForPatientAsync(int fileId, string patientUserId);

    Task<MedicalFile?> GetFileForDoctorAsync(int fileId, string doctorUserId);
}
