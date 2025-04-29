using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("club_services")]
public class ClubService
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [ForeignKey("club_id")]
    [Column("club_id")]

    public int ClubId { get; set; }

    [ForeignKey("service_id")]
    [Column("service_id")]
    public int ServiceId { get; set; }

    public Club Club { get; set; }
    public Service Service { get; set; }
}