using MediCare.Data.Entities;

namespace MediCare.Services.Notifications;

/// <summary>
/// One external notification channel. Returns false (instead of throwing)
/// when the message cannot be sent, so the caller can record the failure.
/// </summary>
public interface INotificationSender
{
    NotificationChannel Channel { get; }

    Task<bool> SendAsync(string destination, string subject, string message);
}
