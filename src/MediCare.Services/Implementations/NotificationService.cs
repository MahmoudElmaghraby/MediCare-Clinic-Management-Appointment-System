using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;
using MediCare.Services.Notifications;
using Microsoft.AspNetCore.Identity;

namespace MediCare.Services.Implementations;

/// <summary>
/// Sends appointment notifications on the channels the target user
/// prefers (SMS, Email, Both, None) and records a receipt per channel.
/// In-app SignalR notifications still fire for connected users even when
/// the external preference is None.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly NotificationFactory _factory;
    private readonly INotificationPublisher? _publisher;

    public NotificationService(
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager,
        NotificationFactory factory,
        INotificationPublisher? publisher = null)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _factory = factory;
        _publisher = publisher;
    }

    public async Task NotifyAsync(int appointmentId, NotificationType type, string targetUserId, string message)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        if (appointment is null)
        {
            return;
        }

        var user = await _userManager.FindByIdAsync(targetUserId);
        if (user is null)
        {
            return;
        }

        if (_publisher is not null)
        {
            var sent = false;
            string? error = null;
            try
            {
                await _publisher.SendToUserAsync(targetUserId, message);
                sent = true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            await AddReceiptAsync(appointmentId, type, NotificationChannel.InApp, sent, error);
        }

        var channels = user.NotificationPreference switch
        {
            NotificationPreference.Sms => new[] { NotificationChannel.Sms },
            NotificationPreference.Email => new[] { NotificationChannel.Email },
            NotificationPreference.Both => new[] { NotificationChannel.Sms, NotificationChannel.Email },
            _ => Array.Empty<NotificationChannel>()
        };

        foreach (var channel in channels)
        {
            var destination = channel == NotificationChannel.Sms ? user.PhoneNumber : user.Email;
            var sent = false;
            string? error = null;

            if (string.IsNullOrWhiteSpace(destination))
            {
                error = channel == NotificationChannel.Sms
                    ? "No phone number on file."
                    : "No email address on file.";
            }
            else
            {
                try
                {
                    var sender = _factory.ForChannel(channel);
                    sent = await sender.SendAsync(destination, "MediCare notification", message);
                    if (!sent)
                    {
                        error = "The provider did not accept the message.";
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }
            }

            await AddReceiptAsync(appointmentId, type, channel, sent, error);
        }
    }

    private async Task AddReceiptAsync(
        int appointmentId,
        NotificationType type,
        NotificationChannel channel,
        bool success,
        string? error)
    {
        await _unitOfWork.NotificationReceipts.AddAsync(new NotificationReceipt
        {
            AppointmentId = appointmentId,
            Type = type,
            Channel = channel,
            SentAt = DateTime.UtcNow,
            Success = success,
            Error = error
        });
        await _unitOfWork.SaveChangesAsync();
    }
}
