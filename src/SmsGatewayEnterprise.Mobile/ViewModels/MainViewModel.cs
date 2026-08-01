using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmsGatewayEnterprise.Mobile.Models;
using SmsGatewayEnterprise.Mobile.Services;

namespace SmsGatewayEnterprise.Mobile.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ISmsStorageService _storageService;
    private readonly IApiSettingsService _settingsService;
    private readonly SmsSyncService _syncService;

    public MainViewModel(ISmsStorageService storageService, IApiSettingsService settingsService, SmsSyncService syncService)
    {
        _storageService = storageService;
        _settingsService = settingsService;
        _syncService = syncService;
        Messages = new ObservableCollection<SmsMessageRecord>();
    }

    [ObservableProperty]
    private string _apiBaseUrl = string.Empty;

    [ObservableProperty]
    private string _apiKey = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Application initialized.";

    [ObservableProperty]
    private bool _isBusy;

    public ObservableCollection<SmsMessageRecord> Messages { get; }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            await _storageService.InitializeAsync();
            var settings = await _settingsService.GetSettingsAsync();
            ApiBaseUrl = settings.BaseUrl;
            ApiKey = settings.ApiKey;
            await LoadMessagesAsync();
            StatusMessage = "Ready to receive and upload SMS messages.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        IsBusy = true;
        try
        {
            await _settingsService.SaveSettingsAsync(new ApiSettings
            {
                BaseUrl = ApiBaseUrl,
                ApiKey = ApiKey
            });

            StatusMessage = "Settings saved successfully.";
            await _syncService.SyncPendingMessagesAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        try
        {
            await LoadMessagesAsync();
            await _syncService.SyncPendingMessagesAsync();
            StatusMessage = "Messages refreshed.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadMessagesAsync()
    {
        var records = await _storageService.GetRecentAsync(25);
        Messages.Clear();
        foreach (var item in records)
        {
            Messages.Add(item);
        }
    }
}
