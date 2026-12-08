namespace MediCare.Services.Notifications;

/// <summary>
/// Twilio and SendGrid settings. Values come from user secrets or App
/// Service configuration; committed files only carry empty placeholders.
/// </summary>
public class NotificationOptions
{
    public string? TwilioAccountSid { get; set; }

    public string? TwilioAuthToken { get; set; }

    public string? TwilioFromNumber { get; set; }

    public string? SendGridApiKey { get; set; }

    public string? SendGridFromEmail { get; set; }

    public string? SendGridFromName { get; set; }

    /// <summary>SMTP host for plain-mail sending (Gmail: smtp.gmail.com).</summary>
    public string? SmtpHost { get; set; }

    public int SmtpPort { get; set; } = 587;

    /// <summary>SMTP login (Gmail address) and app password.</summary>
    public string? SmtpUsername { get; set; }

    public string? SmtpPassword { get; set; }

    public string? SmtpFromEmail { get; set; }

    public string? SmtpFromName { get; set; }

    /// <summary>textbee API key; the phone gateway sends SMS from the owner's SIM.</summary>
    public string? TextbeeApiKey { get; set; }

    /// <summary>textbee API base URL (default https://textbee.dev/api/v1).</summary>
    public string? TextbeeBaseUrl { get; set; }
}
