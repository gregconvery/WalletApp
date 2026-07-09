namespace WalletApp.Services;

public interface IBarcodeService
{
    Task<string> GenerateQRCodeAsync(string data);
    Task<string> GenerateBarcodeAsync(string data);
    Task<bool> RequestCameraPermissionAsync();
}
