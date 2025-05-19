using backend.Models.CustomTypes;
using club_backend.Data;
using club_backend.Models.DataBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers.UserPermissionController;

[ApiController]
[Route("api/[controller]")]
public class UserPermissionController : ControllerBase
{
    private readonly AppDbContext _context;


    public UserPermissionController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet("get/{email}")]
    public async Task<ActionResult<string>> GetPermission(string email)
    {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return NotFound($"User {email} not found.");
        }

        return user.Permission.ToString();
    }


    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<object>>> GetAllUsers()
    {
        var users = await _context.Users
                                  .Select(u => new
                                   {
                                       u.Id,
                                       u.Email,
                                       Permission = u.Permission.ToString()
                                   })
                                  .ToListAsync();

        return Ok(users);
    }


    [HttpPut("set/{id}")]
    public async Task<IActionResult> SetPermission(int id, [FromQuery] string permission)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound();

        if (!Enum.TryParse<UserPermission>(permission, true, out var parsedPermission))
            return BadRequest("Invalid permission.");

        user.Permission = parsedPermission;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}