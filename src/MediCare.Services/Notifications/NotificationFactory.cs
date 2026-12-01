using MediCare.Data.Entities;

namespace MediCare.Services.Notifications;

/// <summary>
/// Returns the sender for a channel. In-app notifications do not go
/// through here; they use the SignalR publisher.
/// </summary>
public class NotificationFactory
{
    private readonly SmsSender _smsSender;
    private readonly EmailSender _emailSender;

    public NotificationFactory(SmsSender smsSender, EmailSender emailSender)
    {
        _smsSender = smsSender;
        _emailSender = emailSender;
    }

    public INotificationSender ForChannel(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Sms => _smsSender,
            NotificationChannel.Email => _emailSender,
            _ => throw new ArgumentException("In-app notifications do not use a sender.", nameof(channel))
        };
    }
}
