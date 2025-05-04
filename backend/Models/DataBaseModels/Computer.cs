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
    public string Chair { get; set; }

    [Column("headset")]
    public string Headset { get; set; }
    
    [Column("computer_mouse")]
    public string Computer_mouse { get; set; }

    [Column("keyboard")]
    public string Keyboard { get; set; }

}