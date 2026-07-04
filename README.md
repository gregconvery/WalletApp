# WalletApp - Customer Loyalty Card Wallet

A modern Android application for managing customer loyalty cards in a digital wallet.

## Features

- 📱 Digital loyalty card storage
- 🎫 QR/Barcode scanning and generation
- 💳 Multiple card management
- 🔒 Secure encrypted storage
- 🔔 Point balance tracking
- 📊 Transaction history
- 🌙 Dark mode support
- 📡 Sync with backend servers

## Technology Stack

- **Language**: Kotlin (Modern Android Standard)
- **UI Framework**: Jetpack Compose
- **Architecture**: MVVM (Model-View-ViewModel)
- **Database**: Room with SQLite
- **Networking**: Retrofit + OkHttp
- **Dependency Injection**: Hilt
- **Testing**: JUnit, Mockito, Espresso
- **Barcode**: ML Kit for QR/Barcode scanning

## Project Structure

```
app/
├── src/
│   ├── main/
│   │   ├── java/com/walletapp/
│   │   │   ├── ui/
│   │   │   │   ├── screens/
│   │   │   │   ├── components/
│   │   │   │   └── theme/
│   │   │   ├── viewmodel/
│   │   │   ├── repository/
│   │   │   ├── data/
│   │   │   │   ├── db/
│   │   │   │   ├── api/
│   │   │   │   └── models/
│   │   │   ├── utils/
│   │   │   └── di/
│   │   └── res/
│   └── test/
├── build.gradle.kts
└── proguard-rules.pro
```

## Getting Started

### Prerequisites
- Android Studio Flamingo or later
- Android SDK API 24+
- Kotlin 1.9+
- Java 11+

### Setup

1. Clone the repository
2. Open in Android Studio
3. Sync Gradle files
4. Run on emulator or device

## Build & Run

```bash
# Debug build
./gradlew assembleDebug

# Release build
./gradlew assembleRelease

# Run tests
./gradlew test
```

## License

MIT License - See LICENSE file for details
