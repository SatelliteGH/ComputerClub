using club_backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using club_backend.Models.DataBase;

namespace club_backend.Controllers.DataBaseControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClubServicesController : ControllerBase
    {
        private readonly AppDbContext _context;


        public ClubServicesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClubServices>>> GetClubServicePrices()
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
        public async Task<ActionResult<ClubServices>> CreateClubService(ClubServices clubServices)
        {
            _context.ClubServices.Add(clubServices);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CreateClubService),
                                   new { clubId = clubServices.ClubId, serviceId = clubServices.ServiceId }, clubServices);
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
    }
}