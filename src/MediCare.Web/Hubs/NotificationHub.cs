using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MediCare.Web.Hubs;

/// <summary>
/// Real-time in-app notifications. Services send through
/// IHubContext, addressed with Clients.User(userId).
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
}
