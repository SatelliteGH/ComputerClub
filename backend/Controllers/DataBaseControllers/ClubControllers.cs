using club_backend.Data;
using Microsoft.AspNetCore.Mvc;
using club_backend.Models;
using club_backend.Data;
using club_backend.Models.DataBase;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers.DataBase;

[ApiController]
[Route("api/[controller]")]
public class ClubsController : ControllerBase
{
    private readonly AppDbContext _context;


    public ClubsController(AppDbContext context)
    {
        _context = context;
    }


    // Получение всех клубов с контактами
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Club>>> GetClubs()
    {
        var clubs = await _context.Clubs.Include(c => c.Contact).ToListAsync();
        return Ok(clubs);
    }


    // Получение клуба по ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Club>> GetClub(int id)
    {
        var club = await _context.Clubs.Include(c => c.Contact).FirstOrDefaultAsync(c => c.Id == id);
        if (club == null)
        {
            return NotFound();
        }

        return Ok(club);
    }


    // Добавление нового клуба
    [HttpPost]
    public async Task<ActionResult<Club>> PostClub(Club club)
    {
        _context.Clubs.Add(club);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetClub), new { id = club.Id }, club);
    }


    // Обновление клуба
    [HttpPut("{id}")]
    public async Task<IActionResult> PutClub(int id, Club club)
    {
        if (id != club.Id)
        {
            return BadRequest();
        }

        _context.Entry(club).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClubExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }


    // Удаление клуба
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClub(int id)
    {
        var club = await _context.Clubs.FindAsync(id);
        if (club == null)
        {
            return NotFound();
        }

        _context.Clubs.Remove(club);
        await _context.SaveChangesAsync();
        return NoContent();
    }


    private bool ClubExists(int id)
    {
        return _context.Clubs.Any(e => e.Id == id);
    }
}