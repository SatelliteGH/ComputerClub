using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.CustomTypes;

namespace club_backend.Models.DataBase;

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("email")]
    public string Email { get; set; }

    [Column("password_hash")]
    public string PasswordHash { get; set; }

    [Column("is_email_verified")]
    public bool IsEmailVerified { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("permission")]
    public UserPermission? Permission { get; set; } = UserPermission.User;

    [Column("verification_code_sent_at")]
    public DateTime? VerificationCodeSentAt { get; set; }

    [ForeignKey("wallet_id")]
    [Column("wallet_id")]
    public int? WalletId { get; set; }
    public Wallet? Wallet { get; set; }
}