using SmsGatewayEnterprise.Mobile.Models;

namespace SmsGatewayEnterprise.Mobile.Services;

public sealed class SmsSyncService
{
    private readonly ISmsStorageService _storageService;
    private readonly IApiSettingsService _settingsService;
    private readonly IApiUploadService _uploadService;

    public SmsSyncService(ISmsStorageService storageService, IApiSettingsService settingsService, IApiUploadService uploadService)
    {
        _storageService = storageService;
        _settingsService = settingsService;
        _uploadService = uploadService;
    }

    public async Task SyncPendingMessagesAsync(CancellationToken cancellationToken = default)
    {
        var pending = await _storageService.GetPendingAsync(cancellationToken);
        if (pending.Count == 0)
        {
            return;
        }

        var settings = await _settingsService.GetSettingsAsync(cancellationToken);
        foreach (var item in pending)
        {
            item.UploadAttempts += 1;
            var success = await _uploadService.UploadAsync(item, settings, cancellationToken);
            await _storageService.UpdateUploadResultAsync(item, success, success ? null : "Upload failed", cancellationToken);
        }
    }
}
