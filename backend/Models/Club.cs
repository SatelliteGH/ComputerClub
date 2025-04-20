using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models;

[Table("clubs")]
public class Club
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("address")]
    public string Address { get; set; }

}