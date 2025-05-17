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
                                 .ToListAsync();
        }


        [HttpGet("GetServicesId/{clubId}")]
        public async Task<ActionResult<IEnumerable<int>>> GetServicesIdByClub(int clubId)
        {
            return await _context.ClubServices.Where(cs => cs.ClubId == clubId)
                                 .Select(cs => cs.ServiceId)
                                 .ToListAsync();
        }

        [HttpGet("GetClubsId/{serviceId}")]
        public async Task<ActionResult<IEnumerable<int>>> GetClubsIdByService(int serviceId)
        {
            return await _context.ClubServices.Where(cs => cs.ServiceId == serviceId)
                                 .Select(cs => cs.ClubId)
                                 .ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<ClubService>> CreateClubService(ClubService clubService)
        {
            _context.ClubServices.Add(clubService);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateClubService),
                                   new { clubId = clubService.ClubId, serviceId = clubService.ServiceId }, clubService);
        }


        [HttpDelete("{clubId}/{serviceId}")]
        public async Task<IActionResult> DeleteClubService(int clubId, int serviceId)
        {
            var clubService = await _context.ClubServices
                                            .FirstOrDefaultAsync(cs => cs.ClubId == clubId &&
                                                                       cs.ServiceId == serviceId);

            if (clubService == null)
            {
                return NotFound();
            }

            _context.ClubServices.Remove(clubService);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateService(int id, [FromBody] Service updated)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            service.Price = updated.Price;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}