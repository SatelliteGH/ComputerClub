using backend.Models.CustomTypes;

namespace club_backend.Models.DTO
{
    public class SessionCreateDto
{
    public string Email { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationHours { get; set; }
    public int ClubId { get; set; }
    public ServiceClass ServiceClass { get; set; }
}

}
