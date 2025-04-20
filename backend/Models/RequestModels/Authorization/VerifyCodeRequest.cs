namespace club_backend.Models.Request.Authorization;

public class VerifyCodeRequest
{
    public string Email { get; set; }
    public string VerificationCode { get; set; }
}