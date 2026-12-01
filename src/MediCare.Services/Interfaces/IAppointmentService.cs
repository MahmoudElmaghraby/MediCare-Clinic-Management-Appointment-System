using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// One free slot for a doctor, in UTC.
/// </summary>
public record TimeSlot(DateTime StartAt, DateTime EndAt);

/// <summary>
/// Core appointment logic: booking with conflict detection, cancel and
/// reschedule inside the 2 hour rule, and doctor confirm/reject.
/// </summary>
public interface IAppointmentService
{
    Task<Appointment> BookAsync(string patientUserId, int doctorId, DateTime startAtUtc, string? notes = null);

    Task CancelAsync(int appointmentId, string userId, string? reason = null, bool isAdmin = false);

    Task RescheduleAsync(int appointmentId, string userId, DateTime newStartAtUtc);

    Task ConfirmAsync(int appointmentId, string doctorUserId);

    Task RejectAsync(int appointmentId, string doctorUserId, string? reason = null);

    Task<bool> IsDoctorAvailable(int doctorId, DateTime startAtUtc, int? slotDurationMinutes = null);

    Task<List<TimeSlot>> GetAvailableSlotsAsync(int doctorId, DateTime fromUtc, DateTime toUtc);

    Task<List<Appointment>> ListForDoctorAsync(int doctorId);

    Task<List<Appointment>> ListForPatientAsync(int patientId);

    Task<List<Appointment>> ListForPatientUserAsync(string patientUserId);
}
