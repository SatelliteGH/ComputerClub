using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase;

[Table("computers")]
public class Computer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("cpu")]
    public string CPU { get; set; }

    [Column("gpu")]
    public string GPU { get; set; }

    [Column("memory")]
    public int Memory { get; set; }

    [Column("resolution")]
    public string Resolution { get; set; }

    [Column("chair")]
    public string chair { get; set; }

    [Column("headset")]
    public string headset { get; set; }
    
    [Column("computer_mouse")]
    public string computer_mouse { get; set; }

    [Column("keyboard")]
    public string keyboard { get; set; }

}