using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("clubs")]
public class Club
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("address")]
    public string Address { get; set; }

    [Column("contact_id")]
    [ForeignKey("contact_id")]
    public int? ContactId { get; set; }
    public virtual Contact Contact { get; set; }

    public ICollection<ClubService> ClubServices { get; set; }
}