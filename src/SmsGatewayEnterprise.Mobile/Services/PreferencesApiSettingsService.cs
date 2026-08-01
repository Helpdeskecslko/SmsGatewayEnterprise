using System.Text.Json;
using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public sealed class PreferencesApiSettingsService : IApiSettingsService
{
    private const string SettingsKey = "ApiSettings";

    public Task<ApiSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var json = Preferences.Default.Get(SettingsKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Task.FromResult(new ApiSettings());
        }

        var settings = JsonSerializer.Deserialize<ApiSettings>(json, SerializerOptions);
        return Task.FromResult(settings ?? new ApiSettings());
    }

    public Task SaveSettingsAsync(ApiSettings settings, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(settings, SerializerOptions);
        Preferences.Default.Set(SettingsKey, json);
        return Task.CompletedTask;
    }

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
}
