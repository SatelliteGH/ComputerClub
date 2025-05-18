using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using club_backend.Models.DataBase;
using club_backend.Data;
using club_backend.Models.DTO;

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
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Session>>> GetSessions()
        {
            var sessions = await _context.Sessions
                                         .Include(s => s.Service)
                                         .Include(s => s.Club)
                                         .Include(s => s.User)
                                         .ToListAsync();
            return Ok(sessions);
        }


        // Получить сессию по id
        [HttpGet("{id}")]
        public async Task<ActionResult<Session>> GetSession(int id)
        {
            var session = await _context.Sessions
                                        .Include(s => s.Service)
                                        .Include(s => s.Club)
                                        .Include(s => s.User)
                                        .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            return Ok(session);
        }


        [HttpPost("book")]
        public async Task<ActionResult> CreateBooking([FromBody] SessionCreateDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return NotFound("Пользователь не найден");

            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ClubId == dto.ClubId && s.ServiceClass == dto.ServiceClass);

            if (service == null) return NotFound("Подходящая услуга не найдена");

           var session = new Session
            {
                StartTime = DateTime.SpecifyKind(dto.StartTime, DateTimeKind.Utc),
                EndTime = DateTime.SpecifyKind(dto.StartTime.AddHours(dto.DurationHours), DateTimeKind.Utc),
                UserId = user.Id,
                ClubId = dto.ClubId,
                ServiceId = service.Id,
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            return Ok("Сессия успешно создана");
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