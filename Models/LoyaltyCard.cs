using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WalletApp.Models;

[Table("loyalty_cards")]
public class LoyaltyCard
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string CardNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Brand { get; set; } = string.Empty;

    public int Points { get; set; } = 0;

    public double Balance { get; set; } = 0.0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime LastUsed { get; set; } = DateTime.UtcNow;

    [MaxLength(20)]
    public string? ExpiryDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public bool IsEncrypted { get; set; } = true;

    public string? BarcodeSvg { get; set; }

    // Navigation
    public virtual ICollection<CardTransaction> Transactions { get; set; } = new List<CardTransaction>();
}

[Table("card_transactions")]
public class CardTransaction
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [ForeignKey(nameof(LoyaltyCard))]
    public int CardId { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public double Amount { get; set; }

    public int PointsEarned { get; set; }

    [MaxLength(200)]
    public string Merchant { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public virtual LoyaltyCard? Card { get; set; }
}
