using System.Net.Http.Json;
using System.Text.Json;

using MediCare.Data.Entities;
using Microsoft.Extensions.Options;

namespace MediCare.Services.Notifications;

/// <summary>
/// SMS through textbee: the message is pushed to the owner's Android
/// phone and sent from its SIM, so the phone's own number is the sender
/// and the carrier plan pays per SMS. textbee itself is free
/// (300 messages/month, no card). The subject is ignored for SMS.
/// </summary>
public class TextbeeSmsSender : INotificationSender
{
    private const string DefaultBaseUrl = "https://textbee.dev/api/v1";

    private readonly NotificationOptions _options;
    private readonly IHttpClientFactory _httpClientFactory;

    public TextbeeSmsSender(IOptions<NotificationOptions> options, IHttpClientFactory httpClientFactory)
    {
        _options = options.Value;
        _httpClientFactory = httpClientFactory;
    }

    public NotificationChannel Channel => NotificationChannel.Sms;

    public async Task<bool> SendAsync(string destination, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(_options.TextbeeApiKey)
            || string.IsNullOrWhiteSpace(destination))
        {
            return false;
        }

        try
        {
            var baseUrl = string.IsNullOrWhiteSpace(_options.TextbeeBaseUrl)
                ? DefaultBaseUrl
                : _options.TextbeeBaseUrl.TrimEnd('/');
            var client = _httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, baseUrl + "/gateway/send-sms");
            request.Headers.Add("x-api-key", _options.TextbeeApiKey);
            request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
            request.Content = JsonContent.Create(new
            {
                message,
                recipients = new[] { destination }
            });

            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            using var body = await response.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(body);
            return json.RootElement.TryGetProperty("success", out var success)
                && success.ValueKind == JsonValueKind.True;
        }
        catch
        {
            return false;
        }
    }
}
