using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace club_backend.Models.DataBase
{
    [Table("sessions")]
    public class Session
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("start_time")]
        public DateTime StartTime { get; set; }

        [Column("end_time")]
        public DateTime EndTime { get; set; }

        [ForeignKey("service_type_id")]
        [Column("service_type_id")]
        public int ServiceTypeId { get; set; }

        public virtual ServiceTypes? ServiceType { get; set; }

        [ForeignKey("club_id")]
        [Column("club_id")]
        public int ClubId { get; set; }

        public virtual Club? Club { get; set; }

        [ForeignKey("user_id")]
        [Column("user_id")]
        public int UserId { get; set; }

        public virtual User? User { get; set; }

        [ForeignKey("transaction_id")]
        [Column("transaction_id")]
        public int TransactionId { get; set; }

        public virtual Transaction? Transaction { get; set; }
    }
}