using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public interface ISmsStorageService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(SmsMessageRecord record, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SmsMessageRecord>> GetRecentAsync(int limit = 50, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SmsMessageRecord>> GetPendingAsync(CancellationToken cancellationToken = default);

    Task UpdateUploadResultAsync(SmsMessageRecord record, bool success, string? error, CancellationToken cancellationToken = default);
}
