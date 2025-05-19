using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table(("services"))]
public class Service
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [ForeignKey("service_type_id")]
    [Column("service_type_id")]
    public int ServiceTypeId { get; set; }

    public ServiceTypes? ServiceType { get; set; }

    [ForeignKey("time_period_id")]
    [Column("time_period_id")]
    public int TimePeriodId { get; set; }

    public TimePeriod? TimePeriod { get; set; }

    [Column("price")]
    public int Price { get; set; }
}