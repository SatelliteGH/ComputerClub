using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("cards")]
public class Card
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("card_number")]
    public string CardNumber { get; set; }

    [ForeignKey("wallet_id")]
    [Column("wallet_id")]
    public int WalletId { get; set; }

    public Wallet? Wallet { get; set; }
}