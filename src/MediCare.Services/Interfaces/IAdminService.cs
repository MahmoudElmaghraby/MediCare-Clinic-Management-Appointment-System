using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// One page of a filtered list.
/// </summary>
public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize);

/// <summary>
/// Filters for the admin appointment list.
/// </summary>
public record AdminAppointmentFilter(
    int? DoctorId,
    AppointmentStatus? Status,
    DateTime? FromUtc,
    DateTime? ToUtc,
    int Page = 1,
    int PageSize = 20);

/// <summary>
/// Admin operations: approve doctors, manage patients, clinic settings,
/// and the filtered appointment list.
/// </summary>
public interface IAdminService
{
    Task<List<Doctor>> ListDoctorsAsync();

    Task ApproveDoctorAsync(int doctorId);

    Task RejectDoctorAsync(int doctorId);

    Task<List<Patient>> ListPatientsAsync(string? search = null);

    Task SetPatientActiveAsync(int patientId, bool isActive);

    Task<PagedResult<Appointment>> ListAppointmentsAsync(AdminAppointmentFilter filter);

    Task<ClinicSettings> GetClinicSettingsAsync();

    Task UpdateClinicSettingsAsync(ClinicSettings settings);
}
