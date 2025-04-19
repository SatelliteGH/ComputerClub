namespace club_backend.Models;

public class VerifyCodeRequest
{
    public string Email { get; set; }
    public string VerificationCode { get; set; }
}