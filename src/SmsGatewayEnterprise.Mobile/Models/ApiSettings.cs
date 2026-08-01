namespace SmsGatewayEnterprise.Mobile.Models;

public sealed class ApiSettings
{
    public string BaseUrl { get; set; } = "https://localhost:7071";

    public string ApiKey { get; set; } = string.Empty;
}
