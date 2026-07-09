using WalletApp.Data;
using WalletApp.Models;

namespace WalletApp.Services;

public class CardService : ICardService
{
    private readonly ICardRepository _repository;
    private readonly IDatabaseService _databaseService;

    public CardService(ICardRepository repository, IDatabaseService databaseService)
    {
        _repository = repository;
        _databaseService = databaseService;
    }

    public async Task<IEnumerable<LoyaltyCard>> GetAllCardsAsync()
    {
        return await _repository.GetAllCardsAsync();
    }

    public async Task<LoyaltyCard?> GetCardByIdAsync(int id)
    {
        return await _repository.GetCardByIdAsync(id);
    }

    public async Task<LoyaltyCard?> GetCardByNumberAsync(string cardNumber)
    {
        return await _repository.GetCardByNumberAsync(cardNumber);
    }

    public async Task AddCardAsync(LoyaltyCard card)
    {
        if (card == null)
            throw new ArgumentNullException(nameof(card));

        card.CreatedAt = DateTime.UtcNow;
        card.LastUsed = DateTime.UtcNow;
        await _repository.AddCardAsync(card);
    }

    public async Task UpdateCardAsync(LoyaltyCard card)
    {
        if (card == null)
            throw new ArgumentNullException(nameof(card));

        card.LastUsed = DateTime.UtcNow;
        await _repository.UpdateCardAsync(card);
    }

    public async Task DeleteCardAsync(int id)
    {
        await _repository.DeleteCardAsync(id);
    }

    public async Task<IEnumerable<CardTransaction>> GetCardTransactionsAsync(int cardId)
    {
        return await _repository.GetCardTransactionsAsync(cardId);
    }

    public async Task AddTransactionAsync(CardTransaction transaction)
    {
        if (transaction == null)
            throw new ArgumentNullException(nameof(transaction));

        transaction.TransactionDate = DateTime.UtcNow;
        await _repository.AddTransactionAsync(transaction);
    }
}
