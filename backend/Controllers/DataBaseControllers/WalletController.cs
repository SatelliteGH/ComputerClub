using club_backend.Data;
using club_backend.Models.DataBase;
using club_backend.Models.RequestModels.Payment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers.DataBaseControllers;

[Route("api/[controller]")]
[ApiController]
public class WalletController : ControllerBase
{
    private readonly AppDbContext _context;


    public WalletController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Wallet>>> GetWallets()
    {
        return await _context.Wallets
                             .ToListAsync();
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<Wallet>> GetWallet(int id)
    {
        var wallet = await _context.Wallets
                                   .FirstOrDefaultAsync(w => w.Id == id);

        if (wallet == null)
        {
            return NotFound();
        }

        return wallet;
    }


    [HttpPost]
    public async Task<ActionResult<Wallet>> CreateWallet([FromBody] Wallet wallet)
    {
        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetWallet), new { id = wallet.Id }, wallet);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWallet(int id, [FromBody] Wallet wallet)
    {
        if (id != wallet.Id)
        {
            return BadRequest();
        }

        _context.Entry(wallet).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!WalletExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }


    [HttpPost("top-up/{walletId}")]
    public async Task<IActionResult> TopUpWallet(int walletId, [FromBody] AmountRequest amountRequest)
    {
        if (amountRequest.Amount <= 0)
        {
            return BadRequest("Negative amount is not allowed.");
        }

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.Id == walletId);

        if (wallet == null)
        {
            return NotFound("Wallet not found.");
        }

        wallet.Balance += amountRequest.Amount;

        _context.Wallets.Update(wallet);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Balance updated.", balance = wallet.Balance });
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWallet(int id)
    {
        var wallet = await _context.Wallets.FindAsync(id);
        if (wallet == null)
        {
            return NotFound();
        }

        _context.Wallets.Remove(wallet);
        await _context.SaveChangesAsync();

        return NoContent();
    }


    private bool WalletExists(int id)
    {
        return _context.Wallets.Any(e => e.Id == id);
    }
}