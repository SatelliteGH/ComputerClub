using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.CustomTypes;

namespace club_backend.Models.DataBase;

[Table("services")]
public class Service
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [ForeignKey("time_period_id")]
    [Column("time_period_id")]
    public int TimePeriodId { get; set; }

    public TimePeriod TimePeriod { get; set; }

    [ForeignKey("computer_id")]
    [Column("computer_id")]
    public int ComputerId { get; set; }

    public Computer Computer { get; set; }

    [Column("service_class")]
    public ServiceClass ServiceClass { get; set; }

    [Column("price")]
    public decimal Price { get; set; }

    public ICollection<ClubService> ClubServices { get; set; }
}