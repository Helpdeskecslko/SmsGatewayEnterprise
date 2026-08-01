using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public interface IApiUploadService
{
    Task<bool> UploadAsync(SmsMessageRecord record, ApiSettings settings, CancellationToken cancellationToken = default);
}
