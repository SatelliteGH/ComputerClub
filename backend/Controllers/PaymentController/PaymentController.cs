using club_backend.Data;
using club_backend.Models.DataBase;
using club_backend.Models.RequestModels.Payment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers.UserWallet;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly AppDbContext _context;


    public PaymentController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet("get-wallet/{email}")]
    public async Task<ActionResult<Wallet>> GetUserWallet(string email)
    {

        email = email.ToLower();
        Console.WriteLine(email);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return NotFound("User not found.");
        }

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.Id == user.WalletId);

        if (wallet == null)
        {
            return NotFound("Wallet not found.");
        }

        return wallet;
    }

    [HttpPost("top-up")]
    public async Task<IActionResult> TopUp([FromBody] TopUpRequest request)
    {
        if (request == null)
        {
            return BadRequest("Incorrect request.");////
        }

        if(request.Amount <= 0)
        {
            return BadRequest("Incorrect amount.");
        }

        await Task.Delay(1000);
        // Immitation of payment processing
        return Ok(new { message = "TopUp successful!" });
    }
}