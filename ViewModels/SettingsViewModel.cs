using System.Windows.Input;
using WalletApp.Services;

namespace WalletApp.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authService;
    private bool enableNotifications = true;
    private bool enableBiometric = true;
    private string appVersion = "1.0.0";

    public bool EnableNotifications
    {
        get => enableNotifications;
        set => SetProperty(ref enableNotifications, value);
    }

    public bool EnableBiometric
    {
        get => enableBiometric;
        set => SetProperty(ref enableBiometric, value);
    }

    public string AppVersion
    {
        get => appVersion;
        set => SetProperty(ref appVersion, value);
    }

    public ICommand LogoutCommand { get; }
    public ICommand ClearCacheCommand { get; }
    public ICommand AboutCommand { get; }

    public SettingsViewModel(IAuthenticationService authService)
    {
        _authService = authService;
        LogoutCommand = new Command(async () => await Logout());
        ClearCacheCommand = new Command(async () => await ClearCache());
        AboutCommand = new Command(async () => await ShowAbout());
    }

    private async Task Logout()
    {
        try
        {
            await _authService.LogoutAsync();
            // Navigate to login
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error logging out: {ex.Message}";
        }
    }

    private async Task ClearCache()
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Clear Cache",
            "This will remove all cached data. Continue?",
            "Yes",
            "No"
        );

        if (confirm)
        {
            // Clear cache logic
        }
    }

    private async Task ShowAbout()
    {
        await Shell.Current.DisplayAlert(
            "About WalletApp",
            $"WalletApp v{AppVersion}\n\nA modern loyalty card wallet application built with .NET MAUI.",
            "OK"
        );
    }
}
