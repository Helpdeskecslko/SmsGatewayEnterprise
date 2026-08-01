using System.Net.Http.Json;
using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public sealed class ApiUploadService : IApiUploadService
{
    private readonly HttpClient _httpClient;

    public ApiUploadService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> UploadAsync(SmsMessageRecord record, ApiSettings settings, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            return false;
        }

        var requestPayload = new
        {
            id = record.Id,
            messageId = record.MessageId,
            sender = record.Sender,
            body = record.Body,
            receivedAtUtc = record.ReceivedAtUtc,
            deviceId = record.DeviceId
        };

        _httpClient.DefaultRequestHeaders.Remove("X-Api-Key");
        if (!string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", settings.ApiKey);
        }

        var response = await _httpClient.PostAsJsonAsync(new Uri(new Uri(settings.BaseUrl), "/api/sms"), requestPayload, cancellationToken);
        return response.IsSuccessStatusCode;
    }
}
