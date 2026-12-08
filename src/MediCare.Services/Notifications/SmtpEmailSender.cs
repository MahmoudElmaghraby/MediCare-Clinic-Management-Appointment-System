using System.Net;
using System.Net.Mail;

using MediCare.Data.Entities;
using Microsoft.Extensions.Options;

namespace MediCare.Services.Notifications;

/// <summary>
/// Email through a plain SMTP server (Gmail SMTP: smtp.gmail.com:587).
/// Free, no card: the account's app password is the only secret.
/// The subject is the email subject.
/// </summary>
public class SmtpEmailSender : INotificationSender
{
    private readonly NotificationOptions _options;

    public SmtpEmailSender(IOptions<NotificationOptions> options)
    {
        _options = options.Value;
    }

    public NotificationChannel Channel => NotificationChannel.Email;

    public async Task<bool> SendAsync(string destination, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(_options.SmtpHost)
            || string.IsNullOrWhiteSpace(_options.SmtpUsername)
            || string.IsNullOrWhiteSpace(_options.SmtpPassword)
            || string.IsNullOrWhiteSpace(_options.SmtpFromEmail)
            || string.IsNullOrWhiteSpace(destination))
        {
            return false;
        }

        try
        {
            using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_options.SmtpUsername, _options.SmtpPassword)
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(_options.SmtpFromEmail, _options.SmtpFromName ?? "MediCare"),
                Subject = subject,
                Body = message
            };
            mail.To.Add(destination);

            await client.SendMailAsync(mail);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
