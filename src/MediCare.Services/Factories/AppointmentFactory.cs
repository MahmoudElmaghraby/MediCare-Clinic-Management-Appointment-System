using MediCare.Data.Entities;

namespace MediCare.Services.Factories;

/// <summary>
/// Builds appointments. A new appointment is always Pending and its end
/// time is the start plus the slot length. Booking rules (approved doctor,
/// working hours, vacations, overlap, future start) live in the booking
/// service, not here.
/// </summary>
public class AppointmentFactory
{
    public Appointment Create(
        int doctorId,
        int patientId,
        DateTime startAt,
        int slotDurationMinutes,
        string? notes = null,
        decimal? cashFee = null)
    {
        if (slotDurationMinutes <= 0)
        {
            throw new ArgumentException("Slot duration must be positive.", nameof(slotDurationMinutes));
        }

        return new Appointment
        {
            DoctorId = doctorId,
            PatientId = patientId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(slotDurationMinutes),
            Status = AppointmentStatus.Pending,
            Notes = notes,
            CashFee = cashFee,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
