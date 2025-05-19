using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.CustomTypes;

namespace club_backend.Models.DataBase;

[Table("service_types")]
public class ServiceTypes
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [ForeignKey("computer_id")]
    [Column("computer_id")]
    public int ComputerId { get; set; }

    public Computer? Computer { get; set; }

    [Column("service_class")]
    public ServiceClass ServiceClass { get; set; }

    [Column("service_name")]
    public string ServiceName { get; set; }
}