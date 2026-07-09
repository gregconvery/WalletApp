# WalletApp - Customer Loyalty Card Wallet (.NET MAUI)

A modern cross-platform mobile and desktop application for managing customer loyalty cards in a digital wallet, built with .NET MAUI.

## Features

- 📱 Digital loyalty card storage (iOS, Android, macOS, Windows)
- 🎫 QR/Barcode scanning and generation
- 💳 Multiple card management
- 🔒 Secure encrypted storage with MAUI SecureStorage
- 🔔 Point balance tracking and history
- 📊 Transaction history and analytics
- 🌙 Dark mode support
- 📡 Sync with backend servers (REST API)
- 🔄 Real-time updates with SignalR
- ☁️ Cloud backup and restore

## Technology Stack

- **Platform**: .NET MAUI (Multi-platform App UI)
- **Language**: C# 12
- **UI Framework**: XAML with C# Markup support
- **Architecture**: MVVM (Model-View-ViewModel)
- **Database**: SQLite with Entity Framework Core
- **Networking**: HttpClient + Refit for API integration
- **Real-time**: SignalR for live updates
- **Security**: MAUI SecureStorage, Data Protection API
- **Barcode**: ZXing.Net.Maui
- **Testing**: xUnit, Moq
- **Package Management**: NuGet

## Supported Platforms

- ✅ iOS 12.0+
- ✅ Android 5.0+ (API 21+)
- ✅ macOS 10.15+
- ✅ Windows 10/11

## Project Structure

```
WalletApp.Maui/
├── MauiProgram.cs
├── App.xaml & App.xaml.cs
├── AppShell.xaml & AppShell.xaml.cs
├── Platforms/
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
├── Views/
│   ├── MainPage.xaml
│   ├── AddCardPage.xaml
│   ├── CardDetailPage.xaml
│   ├── ScanPage.xaml
│   └── SettingsPage.xaml
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── MainViewModel.cs
│   ├── AddCardViewModel.cs
│   ├── CardDetailViewModel.cs
│   └── ScanViewModel.cs
├── Models/
│   ├── LoyaltyCard.cs
│   ├── CardTransaction.cs
│   └── User.cs
├── Services/
│   ├── CardService.cs
│   ├── DatabaseService.cs
│   ├── BarcodeService.cs
│   ├── ApiService.cs
│   └── AuthenticationService.cs
├── Data/
│   ├── WalletDbContext.cs
│   ├── CardRepository.cs
│   └── Migrations/
└── Resources/
    ├── Styles/
    ├── Images/
    └── Fonts/
```

## Prerequisites

- .NET 8 SDK or later
- Visual Studio 2022 (17.3+) with MAUI workload
- Xcode 13+ (for iOS development)
- Android SDK (API 21+)

## Installation & Setup

1. Clone the repository
```bash
git clone https://github.com/gregconvery/WalletApp.git
git checkout NetMaui
```

2. Install .NET MAUI workload
```bash
dotnet workload install maui
```

3. Restore NuGet packages
```bash
dotnet restore
```

## Build & Run

### Debug Build
```bash
# Android
dotnet build -f net8.0-android
dotnet run -f net8.0-android

# iOS
dotnet build -f net8.0-ios
dotnet run -f net8.0-ios

# macOS
dotnet build -f net8.0-maccatalyst
dotnet run -f net8.0-maccatalyst

# Windows
dotnet build -f net8.0-windows
dotnet run -f net8.0-windows
```

### Release Build
```bash
# Android APK
dotnet publish -f net8.0-android -c Release

# iOS IPA
dotnet publish -f net8.0-ios -c Release

# Windows MSIX
dotnet publish -f net8.0-windows -c Release
```

## Configuration

Create `appsettings.json` in the project root:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://your-api.example.com",
    "Timeout": 30
  },
  "Database": {
    "Filename": "walletapp.db"
  },
  "Security": {
    "EnableBiometric": true,
    "EncryptionKey": "your-encryption-key"
  }
}
```

## API Integration

The app communicates with a backend API for:
- User authentication
- Card synchronization
- Transaction history
- Push notifications

Ensure your API endpoint is configured in `appsettings.json`.

## Testing

```bash
# Run unit tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true
```

## Deployment

### Android
- Build signed APK for Google Play Store
- Configure keystore in project properties

### iOS
- Set provisioning profile and team ID
- Archive and upload to App Store Connect

### Windows
- Generate MSIX package
- Sign and distribute via Microsoft Store

## Security Considerations

- All card data encrypted at rest using SecureStorage
- API calls use HTTPS only
- Biometric authentication support
- No card numbers stored in plain text
- Regular security updates

## Contributing

See CONTRIBUTING.md for guidelines.

## License

MIT License - See LICENSE file for details
