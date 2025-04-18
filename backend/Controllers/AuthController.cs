using Microsoft.AspNetCore.Mvc;
using club_backend.Models; // Убедись, что добавил правильный неймспейс для модели
using club_backend.Data;   // Для использования контекста базы данных
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User registerModel)
        {
            // Проверяем, существует ли пользователь с таким же email
            var existingUser = await _context.Users
                                             .FirstOrDefaultAsync(u => u.Email == registerModel.Email);
            if (existingUser != null)
            {
                return BadRequest("Пользователь с таким email уже существует.");
            }

            // Создаем нового пользователя
            var user = new User
            {
                Email = registerModel.Email,
                PasswordHash = registerModel.PasswordHash
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Пользователь успешно зарегистрирован!");
        }
    }
}