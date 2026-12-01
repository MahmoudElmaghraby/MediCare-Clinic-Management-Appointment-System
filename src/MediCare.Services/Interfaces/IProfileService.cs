using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// Editable patient profile fields.
/// </summary>
public record PatientProfile(
    string FullName,
    DateTime? DateOfBirth,
    string? Phone,
    NotificationPreference NotificationPreference,
    string? Address,
    string? Gender);

/// <summary>
/// Everything the patient profile page shows.
/// </summary>
public record ProfileData(
    PatientProfile Profile,
    List<Appointment> Appointments,
    List<MedicalRecord> Records,
    List<Prescription> Prescriptions);

/// <summary>
/// Patient self-service profile: view history, records, and prescriptions,
/// and edit personal info and notification preferences.
/// </summary>
public interface IProfileService
{
    Task<ProfileData?> GetProfileAsync(string userId);

    Task UpdateProfileAsync(string userId, PatientProfile profile);
}
