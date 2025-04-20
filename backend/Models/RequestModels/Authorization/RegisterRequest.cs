namespace club_backend.Models.Request.Authorization;

public class RegisterRequest
{
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}