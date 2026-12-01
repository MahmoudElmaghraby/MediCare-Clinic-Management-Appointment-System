namespace MediCare.Services.Interfaces;

/// <summary>
/// Sends a real-time in-app notification to one user. The SignalR
/// implementation lives in MediCare.Web so Services never references Web.
/// </summary>
public interface INotificationPublisher
{
    Task SendToUserAsync(string userId, string message);
}
