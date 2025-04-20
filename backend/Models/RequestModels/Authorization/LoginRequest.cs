namespace club_backend.Models.Request.Authorization;

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}