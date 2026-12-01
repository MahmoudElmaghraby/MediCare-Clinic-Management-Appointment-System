using MediCare.Data.Entities;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace MediCare.Services.Notifications;

/// <summary>
/// SMS through Twilio. The subject is ignored for SMS.
/// </summary>
public class SmsSender : INotificationSender
{
    private readonly NotificationOptions _options;
    private bool _initialized;

    public SmsSender(IOptions<NotificationOptions> options)
    {
        _options = options.Value;
    }

    public NotificationChannel Channel => NotificationChannel.Sms;

    public async Task<bool> SendAsync(string destination, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(_options.TwilioAccountSid)
            || string.IsNullOrWhiteSpace(_options.TwilioAuthToken)
            || string.IsNullOrWhiteSpace(_options.TwilioFromNumber)
            || string.IsNullOrWhiteSpace(destination))
        {
            return false;
        }

        try
        {
            if (!_initialized)
            {
                TwilioClient.Init(_options.TwilioAccountSid, _options.TwilioAuthToken);
                _initialized = true;
            }

            var result = await MessageResource.CreateAsync(
                to: new PhoneNumber(destination),
                from: new PhoneNumber(_options.TwilioFromNumber),
                body: message);

            return result.ErrorCode is null;
        }
        catch
        {
            return false;
        }
    }
}
