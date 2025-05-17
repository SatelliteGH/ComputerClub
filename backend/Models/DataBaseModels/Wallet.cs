using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("wallets")]
public class Wallet
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("balance", TypeName = "numeric(12,2)")]
    public decimal Balance { get; set; }
}