using MediCare.Data.Entities;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace MediCare.Services.Notifications;

/// <summary>
/// Email through SendGrid.
/// </summary>
public class EmailSender : INotificationSender
{
    private readonly NotificationOptions _options;

    public EmailSender(IOptions<NotificationOptions> options)
    {
        _options = options.Value;
    }

    public NotificationChannel Channel => NotificationChannel.Email;

    public async Task<bool> SendAsync(string destination, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(_options.SendGridApiKey)
            || string.IsNullOrWhiteSpace(_options.SendGridFromEmail)
            || string.IsNullOrWhiteSpace(destination))
        {
            return false;
        }

        try
        {
            var client = new SendGridClient(_options.SendGridApiKey);
            var from = new EmailAddress(
                _options.SendGridFromEmail,
                _options.SendGridFromName ?? "MediCare");
            var to = new EmailAddress(destination);
            var mail = MailHelper.CreateSingleEmail(from, to, subject, message, message);
            var response = await client.SendEmailAsync(mail);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
