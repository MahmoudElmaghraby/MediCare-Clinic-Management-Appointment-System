using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// Doctor listing for patients. Only approved, active doctors are ever returned.
/// </summary>
public interface IDoctorService
{
    Task<List<Doctor>> ListApprovedAsync(
        int? specializationId = null,
        string? location = null,
        DayOfWeek? availabilityDay = null);

    Task<Doctor?> GetApprovedByIdAsync(int id);

    Task<Doctor?> GetByUserIdAsync(string userId);
}
