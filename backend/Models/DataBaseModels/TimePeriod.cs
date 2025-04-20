using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("time_periods")]
public class TimePeriod
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("start_time")]
    public TimeSpan StartTime { get; set; }

    [Column("end_time")]
    public TimeSpan EndTime { get; set; }

    public ICollection<Service> Services { get; set; }
}