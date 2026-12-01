using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// Sends a notification about an appointment to one user, on the channels
/// that user prefers, and records a receipt for every channel.
/// </summary>
public interface INotificationService
{
    Task NotifyAsync(int appointmentId, NotificationType type, string targetUserId, string message);
}
