namespace SmsGatewayEnterprise.Mobile.Models;

public sealed class SmsMessageRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string MessageId { get; set; } = string.Empty;

    public string Sender { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsUploaded { get; set; }

    public int UploadAttempts { get; set; }

    public string? LastError { get; set; }

    public string DeviceId { get; set; } = string.Empty;
}
