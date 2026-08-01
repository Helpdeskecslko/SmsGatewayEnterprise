using Android.App;
using Android.Content;
using Microsoft.Extensions.DependencyInjection;
using SmsGatewayEnterprise.Mobile.Models;
using SmsGatewayEnterprise.Mobile.Services;

namespace SmsGatewayEnterprise.Mobile.Platforms.Android.Receivers;

[BroadcastReceiver(Enabled = true, Exported = true)]
[IntentFilter(new[] { "android.provider.Telephony.SMS_RECEIVED" }, Priority = 2147483647)]
public sealed class SmsBroadcastReceiver : BroadcastReceiver
{
    public override async void OnReceive(Context? context, Intent? intent)
    {
        if (context is null || intent is null)
        {
            return;
        }

        var pdus = intent.Extras?.Get("pdus");
        if (pdus is null)
        {
            return;
        }

        var record = new SmsMessageRecord
        {
            MessageId = Guid.NewGuid().ToString("N"),
            Sender = "Incoming SMS",
            Body = "SMS payload received by the Android receiver.",
            DeviceId = "android-device",
            IsUploaded = false
        };

        var services = Microsoft.Maui.Controls.Application.Current?.Handler?.MauiContext?.Services;
        var storageService = services?.GetRequiredService<ISmsStorageService>();
        var syncService = services?.GetRequiredService<SmsSyncService>();
        if (storageService is null || syncService is null)
        {
            return;
        }

        await storageService.SaveAsync(record);
        await syncService.SyncPendingMessagesAsync();
    }
}
