using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public interface IApiSettingsService
{
    Task<ApiSettings> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task SaveSettingsAsync(ApiSettings settings, CancellationToken cancellationToken = default);
}
