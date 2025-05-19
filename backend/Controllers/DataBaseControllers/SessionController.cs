using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using club_backend.Models.DataBase;
using club_backend.Data;

namespace club_backend.Controllers.DataBaseControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly AppDbContext _context;


        public SessionController(AppDbContext context)
        {
            _context = context;
        }


        // Получить все сессии
        [HttpGet("short")]
        public async Task<ActionResult<IEnumerable<Session>>> GetSessions()
        {
            var sessions = await _context.Sessions
                                         .Include(s => s.ServiceType)
                                         .Include(s => s.Club)
                                         .Include(s => s.User)
                                         .ToListAsync();
            return Ok(sessions);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Session>>> GetSessionsShort()
        {
            var sessions = await _context.Sessions
                                         .Include(s => s.Club)
                                         .Include(s => s.ServiceType)
                                         .Include(s => s.User)
                                         .Include(s => s.Transaction)
                                         .ToListAsync();
            return Ok(sessions);
        }


        // Получить сессию по id
        [HttpGet("{id}")]
        public async Task<ActionResult<Session>> GetSession(int id)
        {
            var session = await _context.Sessions
                                        .Include(s => s.ServiceType)
                                        .Include(s => s.Club)
                                        .Include(s => s.User)
                                        .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            return Ok(session);
        }


        [HttpPost]
        public async Task<ActionResult<Session>> CreateSession(Session session)
        {
            if (session == null)
            {
                return BadRequest("Invalid data.");
            }

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSession), new { id = session.Id }, session);
        }


        // Обновить сессию
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSession(int id, Session session)
        {
            if (id != session.Id)
            {
                return BadRequest("ID mismatch.");
            }

            _context.Entry(session).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SessionExists(id))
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


        // Удалить сессию
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
            {
                return NotFound();
            }

            _context.Sessions.Remove(session);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.Id == id);
        }
    }
}