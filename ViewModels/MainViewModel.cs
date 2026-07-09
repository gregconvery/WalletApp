using System.Collections.ObjectModel;
using System.Windows.Input;
using WalletApp.Models;
using WalletApp.Services;

namespace WalletApp.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly ICardService _cardService;
    private ObservableCollection<LoyaltyCard> cards = new();

    public ObservableCollection<LoyaltyCard> Cards
    {
        get => cards;
        set => SetProperty(ref cards, value);
    }

    public ICommand LoadCardsCommand { get; }
    public ICommand AddCardCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand DeleteCardCommand { get; }

    public MainViewModel(ICardService cardService)
    {
        _cardService = cardService;
        LoadCardsCommand = new Command(async () => await LoadCards());
        AddCardCommand = new Command(async () => await AddCard());
        RefreshCommand = new Command(async () => await LoadCards());
        DeleteCardCommand = new Command<int>(async (id) => await DeleteCard(id));
    }

    public async Task LoadCards()
    {
        if (IsLoading)
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = null;
            var cardList = await _cardService.GetAllCardsAsync();
            Cards = new ObservableCollection<LoyaltyCard>(cardList);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading cards: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task AddCard()
    {
        await Shell.Current.GoToAsync("addcard");
    }

    private async Task DeleteCard(int id)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Delete Card",
            "Are you sure you want to delete this card?",
            "Yes",
            "No"
        );

        if (confirm)
        {
            try
            {
                await _cardService.DeleteCardAsync(id);
                await LoadCards();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error deleting card: {ex.Message}";
            }
        }
    }
}
