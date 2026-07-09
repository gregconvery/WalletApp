using System.Windows.Input;
using WalletApp.Models;
using WalletApp.Services;

namespace WalletApp.ViewModels;

public class AddCardViewModel : BaseViewModel
{
    private readonly ICardService _cardService;
    private string cardName = string.Empty;
    private string cardNumber = string.Empty;
    private string brand = string.Empty;
    private string points = "0";

    public string CardName
    {
        get => cardName;
        set => SetProperty(ref cardName, value);
    }

    public string CardNumber
    {
        get => cardNumber;
        set => SetProperty(ref cardNumber, value);
    }

    public string Brand
    {
        get => brand;
        set => SetProperty(ref brand, value);
    }

    public string Points
    {
        get => points;
        set => SetProperty(ref points, value);
    }

    public ICommand SaveCardCommand { get; }
    public ICommand CancelCommand { get; }

    public AddCardViewModel(ICardService cardService)
    {
        _cardService = cardService;
        SaveCardCommand = new Command(async () => await SaveCard());
        CancelCommand = new Command(async () => await Cancel());
    }

    private async Task SaveCard()
    {
        if (string.IsNullOrWhiteSpace(CardName) || string.IsNullOrWhiteSpace(CardNumber))
        {
            ErrorMessage = "Please fill in all required fields";
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var card = new LoyaltyCard
            {
                Name = CardName,
                CardNumber = CardNumber,
                Brand = Brand,
                Points = int.TryParse(Points, out var p) ? p : 0,
                CreatedAt = DateTime.UtcNow
            };

            await _cardService.AddCardAsync(card);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error saving card: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task Cancel()
    {
        await Shell.Current.GoToAsync("..");
    }
}
