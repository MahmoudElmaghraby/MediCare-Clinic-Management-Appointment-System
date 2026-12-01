namespace MediCare.Data.Entities;

/// <summary>
/// Appointment lifecycle. Terminal states: Completed, Cancelled, NoShow.
/// </summary>
public enum AppointmentStatus
{
    Pending = 0,
    Confirmed = 1,
    Completed = 2,
    Cancelled = 3,
    NoShow = 4
}
