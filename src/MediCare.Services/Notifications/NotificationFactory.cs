using MediCare.Data.Entities;
using Microsoft.Extensions.Options;

namespace MediCare.Services.Notifications;

/// <summary>
/// Returns the sender for a channel. In-app notifications do not go
/// through here; they use the SignalR publisher.
/// Free providers win when configured: textbee for SMS (phone gateway),
/// plain SMTP for email (Gmail). Otherwise the Twilio/SendGrid senders
/// are used, unchanged.
/// </summary>
public class NotificationFactory
{
    private readonly SmsSender _twilioSmsSender;
    private readonly TextbeeSmsSender _textbeeSmsSender;
    private readonly EmailSender _sendGridEmailSender;
    private readonly SmtpEmailSender _smtpEmailSender;
    private readonly NotificationOptions _options;

    public NotificationFactory(
        SmsSender twilioSmsSender,
        TextbeeSmsSender textbeeSmsSender,
        EmailSender sendGridEmailSender,
        SmtpEmailSender smtpEmailSender,
        IOptions<NotificationOptions> options)
    {
        _twilioSmsSender = twilioSmsSender;
        _textbeeSmsSender = textbeeSmsSender;
        _sendGridEmailSender = sendGridEmailSender;
        _smtpEmailSender = smtpEmailSender;
        _options = options.Value;
    }

    public INotificationSender ForChannel(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Sms => string.IsNullOrWhiteSpace(_options.TextbeeApiKey)
                ? _twilioSmsSender
                : _textbeeSmsSender,
            NotificationChannel.Email => string.IsNullOrWhiteSpace(_options.SmtpPassword)
                ? _sendGridEmailSender
                : _smtpEmailSender,
            _ => throw new ArgumentException("In-app notifications do not use a sender.", nameof(channel))
        };
    }
}
