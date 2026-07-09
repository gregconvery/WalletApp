using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using WalletApp.Services;
using WalletApp.ViewModels;
using WalletApp.Views;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace WalletApp;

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
                fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
            })
            .UseZXingBarcodeScanner();

        // Configuration
        var appConfig = new ConfigurationBuilder()
            .AddJsonStream(LoadConfiguration())
            .Build();

        builder.Services.AddSingleton(appConfig);

        // Logging
        builder
            .Logging
            .AddDebug()
            .SetMinimumLevel(LogLevel.Debug);

        // Services
        RegisterServices(builder.Services);

        // ViewModels
        RegisterViewModels(builder.Services);

        // Views
        RegisterViews(builder.Services);

        return builder.Build();
    }

    private static Stream LoadConfiguration()
    {
        var assembly = typeof(MauiProgram).Assembly;
        var resource = assembly.GetManifestResourceStream("WalletApp.appsettings.json");
        return resource ?? new MemoryStream();
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IDatabaseService, DatabaseService>();
        services.AddSingleton<ICardService, CardService>();
        services.AddSingleton<IAuthenticationService, AuthenticationService>();
        services.AddSingleton<IBarcodeService, BarcodeService>();
        services.AddSingleton<IApiService, ApiService>();
        services.AddSingleton(WeakReferenceMessenger.Default);
    }

    private static void RegisterViewModels(IServiceCollection services)
    {
        services.AddTransient<MainViewModel>();
        services.AddTransient<AddCardViewModel>();
        services.AddTransient<CardDetailViewModel>();
        services.AddTransient<ScanViewModel>();
        services.AddTransient<SettingsViewModel>();
    }

    private static void RegisterViews(IServiceCollection services)
    {
        services.AddTransient<MainPage>();
        services.AddTransient<AddCardPage>();
        services.AddTransient<CardDetailPage>();
        services.AddTransient<ScanPage>();
        services.AddTransient<SettingsPage>();
    }
}
