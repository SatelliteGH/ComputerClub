using club_backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using club_backend.Models.DataBase;

namespace club_backend.Controllers.DataBaseControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClubServiceController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClubServiceController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClubService>>> GetClubServices()
        {
            return await _context.ClubServices
                .Include(cs => cs.Club)  // Подгружаем связанные клубы
                .Include(cs => cs.Service)  // Подгружаем связанные услуги
                .ToListAsync();
        }

        [HttpGet("{clubId}/{serviceId}")]
        public async Task<ActionResult<ClubService>> GetClubService(int clubId, int serviceId)
        {
            var clubService = await _context.ClubServices
                .Include(cs => cs.Club)
                .Include(cs => cs.Service)
                .FirstOrDefaultAsync(cs => cs.ClubId == clubId && cs.ServiceId == serviceId);

            if (clubService == null)
            {
                return NotFound();
            }

            return clubService;
        }

        [HttpPost]
        public async Task<ActionResult<ClubService>> CreateClubService(ClubService clubService)
        {
            _context.ClubServices.Add(clubService);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetClubService), new { clubId = clubService.ClubId, serviceId = clubService.ServiceId }, clubService);
        }

        [HttpDelete("{clubId}/{serviceId}")]
        public async Task<IActionResult> DeleteClubService(int clubId, int serviceId)
        {
            var clubService = await _context.ClubServices
                .FirstOrDefaultAsync(cs => cs.ClubId == clubId && cs.ServiceId == serviceId);

            if (clubService == null)
            {
                return NotFound();
            }

            _context.ClubServices.Remove(clubService);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}