using SmsGatewayEnterprise.Api.Models;

namespace SmsGatewayEnterprise.Api.Services;

public interface ISmsRepository
{
    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(SmsInboundMessage message, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SmsInboundMessage>> GetRecentAsync(int limit = 100, CancellationToken cancellationToken = default);
}
