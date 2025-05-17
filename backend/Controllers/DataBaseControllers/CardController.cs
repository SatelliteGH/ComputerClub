using club_backend.Data;
using club_backend.Models.DataBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers.DataBaseControllers;

[Route("api/[controller]")]
[ApiController]
public class CardController : ControllerBase
{
    private readonly AppDbContext _context;


    public CardController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Card>>> GetCards()
    {
        return await _context.Cards
                             .Include(c => c.Wallet)
                             .ToListAsync();
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<Card>> GetCard(int id)
    {
        var card = await _context.Cards
                                 .Include(c => c.Wallet)
                                 .FirstOrDefaultAsync(c => c.Id == id);

        if (card == null)
        {
            return NotFound();
        }

        return card;
    }


    [HttpGet("wallet/{walletId}")]
    public async Task<ActionResult<IEnumerable<Card>>> GetCardsByWallet(int walletId)
    {
        var walletExists = await _context.Wallets.AnyAsync(w => w.Id == walletId);
        if (!walletExists)
        {
            return NotFound($"Wallet with ID {walletId} does not exist.");
        }

        var cards = await _context.Cards
                                  .Where(c => c.WalletId == walletId)
                                  .ToListAsync();

        return Ok(cards);
    }


    [HttpPost]
    public async Task<ActionResult<Card>> CreateCard([FromBody] Card card)
    {
        var walletExists = await _context.Wallets.AnyAsync(w => w.Id == card.WalletId);
        if (!walletExists)
        {
            return BadRequest("Wallet with given ID does not exist.");
        }

        _context.Cards.Add(card);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCard), new { id = card.Id }, card);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCard(int id, [FromBody] Card card)
    {
        if (id != card.Id)
        {
            return BadRequest();
        }

        _context.Entry(card).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CardExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCard(int id)
    {
        var card = await _context.Cards.FindAsync(id);
        if (card == null)
        {
            return NotFound();
        }

        _context.Cards.Remove(card);
        await _context.SaveChangesAsync();

        return NoContent();
    }


    private bool CardExists(int id)
    {
        return _context.Cards.Any(c => c.Id == id);
    }
}