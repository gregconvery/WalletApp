using System.Windows.Input;
using WalletApp.Services;

namespace WalletApp.ViewModels;

public class ScanViewModel : BaseViewModel
{
    private readonly IBarcodeService _barcodeService;
    private string scannedText = string.Empty;
    private bool isTorchOn = false;

    public string ScannedText
    {
        get => scannedText;
        set => SetProperty(ref scannedText, value);
    }

    public bool IsTorchOn
    {
        get => isTorchOn;
        set => SetProperty(ref isTorchOn, value);
    }

    public ICommand ToggleTorchCommand { get; }
    public ICommand UseScannedValueCommand { get; }

    public ScanViewModel(IBarcodeService barcodeService)
    {
        _barcodeService = barcodeService;
        ToggleTorchCommand = new Command(() => IsTorchOn = !IsTorchOn);
        UseScannedValueCommand = new Command(async () => await UseScannedValue());
    }

    public void OnBarcodeDetected(string barcode)
    {
        ScannedText = barcode;
    }

    private async Task UseScannedValue()
    {
        if (string.IsNullOrEmpty(ScannedText))
        {
            ErrorMessage = "No barcode scanned";
            return;
        }

        try
        {
            // Navigate back and pass the scanned value
            var navigationParameter = new Dictionary<string, object>
            {
                { "scannedCardNumber", ScannedText }
            };
            await Shell.Current.GoToAsync("..", navigationParameter);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error processing scanned value: {ex.Message}";
        }
    }
}
