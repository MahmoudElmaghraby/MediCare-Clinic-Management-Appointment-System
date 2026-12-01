namespace MediCare.Data.Entities;

public enum NotificationType
{
    Booking = 0,
    Confirmation = 1,
    Rejection = 2,
    Cancellation = 3,
    Reminder = 4
}

public enum NotificationChannel
{
    InApp = 0,
    Sms = 1,
    Email = 2
}

/// <summary>
/// Audit row for a sent (or failed) notification. The reminder job uses
/// this to make sure a 24 hour reminder is sent once only.
/// </summary>
public class NotificationReceipt : BaseEntity
{
    public int AppointmentId { get; set; }

    public Appointment? Appointment { get; set; }

    public NotificationType Type { get; set; }

    public NotificationChannel Channel { get; set; }

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool Success { get; set; }

    public string? Error { get; set; }
}
