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
    public async Task<ActionResult<UserPermission>> GetPermission(string email)
    {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return NotFound($"User {email} not found.");
        }

        return user.Permission ?? UserPermission.User;
    }
}