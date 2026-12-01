using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// One medication line on a new prescription.
/// </summary>
public record PrescriptionItemInput(
    string MedicationName,
    string Dosage,
    string Frequency,
    string Duration,
    string? Instructions);

/// <summary>
/// Prescriptions. Only the treating doctor can issue one; patients can
/// view and print their own.
/// </summary>
public interface IPrescriptionService
{
    Task<Prescription> CreateAsync(
        string doctorUserId,
        int appointmentId,
        string? notes,
        List<PrescriptionItemInput> items);

    Task<Prescription?> GetByAppointmentIdAsync(int appointmentId);

    Task<Prescription?> GetByIdAsync(int prescriptionId);

    Task<List<Prescription>> ListForPatientUserAsync(string patientUserId);

    Task<Prescription?> GetForPatientAsync(int prescriptionId, string patientUserId);
}
