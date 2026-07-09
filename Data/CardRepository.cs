using Microsoft.EntityFrameworkCore;
using WalletApp.Models;

namespace WalletApp.Data;

public class CardRepository : ICardRepository
{
    private readonly WalletDbContext _context;

    public CardRepository(WalletDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LoyaltyCard>> GetAllCardsAsync()
    {
        return await _context.Cards
            .OrderByDescending(c => c.LastUsed)
            .ToListAsync();
    }

    public async Task<LoyaltyCard?> GetCardByIdAsync(int id)
    {
        return await _context.Cards
            .Include(c => c.Transactions)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<LoyaltyCard?> GetCardByNumberAsync(string cardNumber)
    {
        return await _context.Cards
            .FirstOrDefaultAsync(c => c.CardNumber == cardNumber);
    }

    public async Task AddCardAsync(LoyaltyCard card)
    {
        _context.Cards.Add(card);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCardAsync(LoyaltyCard card)
    {
        _context.Cards.Update(card);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCardAsync(int id)
    {
        var card = await GetCardByIdAsync(id);
        if (card != null)
        {
            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<CardTransaction>> GetCardTransactionsAsync(int cardId)
    {
        return await _context.Transactions
            .Where(t => t.CardId == cardId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task AddTransactionAsync(CardTransaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
    }
}
