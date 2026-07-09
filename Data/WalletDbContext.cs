using Microsoft.EntityFrameworkCore;
using WalletApp.Models;

namespace WalletApp.Data;

public class WalletDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<LoyaltyCard> Cards { get; set; }
    public DbSet<CardTransaction> Transactions { get; set; }

    public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // LoyaltyCard configuration
        modelBuilder.Entity<LoyaltyCard>()
            .HasMany(c => c.Transactions)
            .WithOne(t => t.Card)
            .HasForeignKey(t => t.CardId);

        // CardTransaction configuration
        modelBuilder.Entity<CardTransaction>().HasIndex(t => t.CardId);
    }
}
