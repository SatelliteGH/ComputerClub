using club_backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using club_backend.Models.DataBase;

namespace club_backend.Controllers.DataBaseControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceTypesController : ControllerBase
    {
        private readonly AppDbContext _context;


        public ServiceTypesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceTypes>>> GetServices()
        {
            return await _context.ServiceTypes
                                 .Include(s => s.Computer)
                                 .ToListAsync();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceTypes>> GetService(int id)
        {
            var service = await _context.ServiceTypes
                                        .Include(s => s.Computer)
                                        .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                return NotFound();
            }

            return service;
        }


        [HttpPost]
        public async Task<ActionResult<ServiceTypes>> CreateService(Models.DataBase.ServiceTypes serviceTypes)
        {
            _context.ServiceTypes.Add(serviceTypes);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetService), new { id = serviceTypes.Id }, serviceTypes);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateService(int id, Models.DataBase.ServiceTypes serviceTypes)
        {
            if (id != serviceTypes.Id)
            {
                return BadRequest();
            }

            _context.Entry(serviceTypes).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServiceExists(id))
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


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.ServiceTypes.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            _context.ServiceTypes.Remove(service);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        private bool ServiceExists(int id)
        {
            return _context.ServiceTypes.Any(e => e.Id == id);
        }
    }
}