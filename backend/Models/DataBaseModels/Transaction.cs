using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("transactions")]
public class Transaction
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("transaction_timestamp")]
    public DateTime TransactionTimestamp { get; set; }

    [Column("transaction_value", TypeName = "numeric(12,2)")]
    public decimal TransactionValue { get; set; }

    [ForeignKey("wallet_id")]
    [Column("wallet_id")]
    public int WalletId { get; set; }

    public Wallet Wallet { get; set; }
}