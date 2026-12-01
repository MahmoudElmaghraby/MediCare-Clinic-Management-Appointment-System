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
}
