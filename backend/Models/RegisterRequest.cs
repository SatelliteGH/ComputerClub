namespace club_backend.Models;

public class RegisterRequest
{
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}