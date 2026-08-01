namespace SmsGatewayEnterprise.Api.Models;

public sealed class SmsInboundMessage
{
    public Guid Id { get; set; }

    public string MessageId { get; set; } = string.Empty;

    public string Sender { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;

    public string DeviceId { get; set; } = string.Empty;
}
