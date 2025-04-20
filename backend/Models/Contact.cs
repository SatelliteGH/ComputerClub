using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models;

[Table("contacts")]
public class Contact
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("phone_number")]
    public string PhoneNumber { get; set; }

    [Column("email")]
    public string Email { get; set; }
}