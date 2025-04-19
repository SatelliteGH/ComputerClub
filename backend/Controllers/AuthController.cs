using Microsoft.AspNetCore.Mvc;
using club_backend.Models;
using club_backend.Data;
using club_backend.Services;
using club_backend.Utilities;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly VerificationCodeService _verificationCodeService;
        private readonly EmailService _emailService;


        public AuthController(AppDbContext context, VerificationCodeService verificationCodeService,
                              EmailService emailService)
        {
            _context = context;
            _verificationCodeService = verificationCodeService;
            _emailService = emailService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest registerModel)
        {
            var existingUser = await _context.Users
                                             .FirstOrDefaultAsync(u => u.Email == registerModel.Email);
            if (existingUser != null && !existingUser.IsEmailVerified)
            {
                if (existingUser.VerificationCodeSentAt.HasValue &&
                    existingUser.VerificationCodeSentAt.Value.AddMinutes(10) < DateTime.UtcNow)
                {
                    existingUser.VerificationCode = "";
                    existingUser.VerificationCodeSentAt = null;
                    _context.Update(existingUser);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    return Ok("User is already registered, but email is not verified.");
                }
            }

            string verificationCode = VerificationCodeUtility.GenerateVerificationCode();

            var user = new User
            {
                Email = registerModel.Email,
                PasswordHash = HashUtility.GenerateHash(registerModel.PasswordHash),
                IsEmailVerified = false,
                VerificationCode = verificationCode,
                VerificationCodeSentAt = DateTime.UtcNow,
            };

            _verificationCodeService.StoreCode(registerModel.Email, verificationCode);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _emailService.SendVerificationEmailAsync(registerModel.Email, verificationCode);

            return Ok($"The code has been sent to your email: {registerModel.Email}");
        }


        [HttpPost("verify")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeRequest request)
        {
            if (_verificationCodeService.IsValidCode(request.Email, request.VerificationCode))
            {
                _verificationCodeService.RemoveCode(request.Email);

                User? user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                {
                    return NotFound("User not found.");
                }

                user.IsEmailVerified = true;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                return Ok("Email verified successfully!");
            }

            return BadRequest("Invalid verification code.");
        }
    }
}