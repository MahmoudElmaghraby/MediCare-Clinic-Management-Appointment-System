using MediCare.Services.Interfaces;
using MediCare.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace MediCare.Web.Services;

/// <summary>
/// Sends in-app notifications through SignalR. Registered in Program.cs.
/// </summary>
public class SignalRNotificationPublisher : INotificationPublisher
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationPublisher(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task SendToUserAsync(string userId, string message)
    {
        return _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", message);
    }
}
