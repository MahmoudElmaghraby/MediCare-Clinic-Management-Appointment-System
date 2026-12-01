namespace MediCare.Data.Entities;

/// <summary>
/// External notification channels a user wants. In-app SignalR
/// notifications still fire for connected users.
/// </summary>
public enum NotificationPreference
{
    None = 0,
    Sms = 1,
    Email = 2,
    Both = 3
}
