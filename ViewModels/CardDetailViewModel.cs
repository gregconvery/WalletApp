using System.Collections.ObjectModel;
using System.Windows.Input;
using WalletApp.Models;
using WalletApp.Services;

namespace WalletApp.ViewModels;

public class CardDetailViewModel : BaseViewModel
{
    private readonly ICardService _cardService;
    private LoyaltyCard? selectedCard;
    private ObservableCollection<CardTransaction> transactions = new();

    public LoyaltyCard? SelectedCard
    {
        get => selectedCard;
        set => SetProperty(ref selectedCard, value);
    }

    public ObservableCollection<CardTransaction> Transactions
    {
        get => transactions;
        set => SetProperty(ref transactions, value);
    }

    public ICommand EditCardCommand { get; }
    public ICommand DeleteCardCommand { get; }
    public ICommand LoadDetailsCommand { get; }

    public CardDetailViewModel(ICardService cardService)
    {
        _cardService = cardService;
        EditCardCommand = new Command(async () => await EditCard());
        DeleteCardCommand = new Command(async () => await DeleteCard());
        LoadDetailsCommand = new Command<int>(async (id) => await LoadCardDetails(id));
    }

    public async Task LoadCardDetails(int cardId)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;
            SelectedCard = await _cardService.GetCardByIdAsync(cardId);
            if (SelectedCard != null)
            {
                await LoadTransactions(cardId);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading card details: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadTransactions(int cardId)
    {
        try
        {
            var txns = await _cardService.GetCardTransactionsAsync(cardId);
            Transactions = new ObservableCollection<CardTransaction>(txns);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading transactions: {ex.Message}";
        }
    }

    private async Task EditCard()
    {
        // Navigation to edit page
        await Shell.Current.GoToAsync("editcard");
    }

    private async Task DeleteCard()
    {
        if (SelectedCard == null) return;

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
                await _cardService.DeleteCardAsync(SelectedCard.Id);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error deleting card: {ex.Message}";
            }
        }
    }
}
