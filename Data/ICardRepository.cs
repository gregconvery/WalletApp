using WalletApp.Models;

namespace WalletApp.Data;

public interface ICardRepository
{
    Task<IEnumerable<LoyaltyCard>> GetAllCardsAsync();
    Task<LoyaltyCard?> GetCardByIdAsync(int id);
    Task<LoyaltyCard?> GetCardByNumberAsync(string cardNumber);
    Task AddCardAsync(LoyaltyCard card);
    Task UpdateCardAsync(LoyaltyCard card);
    Task DeleteCardAsync(int id);
    Task<IEnumerable<CardTransaction>> GetCardTransactionsAsync(int cardId);
    Task AddTransactionAsync(CardTransaction transaction);
}
