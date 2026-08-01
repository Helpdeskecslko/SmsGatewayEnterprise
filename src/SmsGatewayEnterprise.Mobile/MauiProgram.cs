using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmsGatewayEnterprise.Mobile.Services;
using SmsGatewayEnterprise.Mobile.ViewModels;

namespace SmsGatewayEnterprise.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<IApiSettingsService, PreferencesApiSettingsService>();
        builder.Services.AddSingleton<ISmsStorageService, SqliteSmsStorageService>();
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddSingleton<IApiUploadService, ApiUploadService>();
        builder.Services.AddSingleton<SmsSyncService>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        return builder.Build();
    }
}
