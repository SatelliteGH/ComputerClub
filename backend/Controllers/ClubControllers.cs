using club_backend.Data;
using Microsoft.AspNetCore.Mvc;
using club_backend.Models;
using club_backend.Data;

namespace club_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClubController : ControllerBase
    {
        private readonly AppDbContext _context;


        public ClubController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult GetClubs()
        {
            var clubs = _context.Clubs
                                .ToList();
            return Ok(clubs);
        }


        [HttpGet("{id}")]
        public IActionResult GetClubById(int id)
        {
            var club = _context.Clubs.FirstOrDefault(c => c.Id == id);
            if (club == null)
            {
                return NotFound();
            }

            return Ok(club);
        }
    }
}