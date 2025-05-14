namespace club_backend.Models.RequestModels.Payment;

public class TopUpRequest
{
    public int CardNumber { get; set; }
    public string Cvv { get; set; }
    public decimal Amount { get; set; }
}