using Microsoft.AspNetCore.Mvc;
using club_backend.Data;
using club_backend.Models.DataBase;
using club_backend.Models.Request.Authorization;
using club_backend.Services;
using club_backend.Utilities;
using Microsoft.EntityFrameworkCore;

namespace club_backend.Controllers.Authorization;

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


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        var existingUser = await _context.Users
                                         .FirstOrDefaultAsync(u => u.Email == loginRequest.Email);

        if (existingUser == null)
        {
            return NotFound("User not found.");
        }

        if (!HashUtility.VerifyHash(loginRequest.Password, existingUser.PasswordHash))
        {
            return Unauthorized("Invalid password.");
        }

        HttpContext.Session.SetString("UserId", existingUser.Id.ToString());
        if(existingUser.Permission != null)
            HttpContext.Session.SetString("UserPermission", ((int)existingUser.Permission).ToString());


        return Ok("Login successful.");
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
    {
        var existingUser = await _context.Users
                                         .FirstOrDefaultAsync(u => u.Email == registerRequest.Email);

        bool userExists = existingUser != null;
        bool userIsVerified = userExists && existingUser.IsEmailVerified;

        if (userExists && userIsVerified)
        {
            return BadRequest("User is already registered and verified.");
        }

        if (userExists && !userIsVerified)
        {
            if (existingUser.VerificationCodeSentAt.HasValue &&
                existingUser.VerificationCodeSentAt.Value.AddMinutes(10) < DateTime.UtcNow)
            {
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
            Email = registerRequest.Email,
            PasswordHash = HashUtility.GenerateHash(registerRequest.PasswordHash),
            IsEmailVerified = false,
            VerificationCodeSentAt = DateTime.UtcNow,
            Wallet = new Wallet()
        };

        _verificationCodeService.StoreCode(registerRequest.Email, verificationCode);
        Console.WriteLine($"Verification code for {registerRequest.Email}: {verificationCode}");

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        await _emailService.SendVerificationEmailAsync(registerRequest.Email, verificationCode);

        return Ok($"The code has been sent to your email: {registerRequest.Email}");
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


    [HttpGet("check-session")]
    public IActionResult CheckSession()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId != null)
            return Ok();
        return Unauthorized();
    }


    [HttpGet("check-permission")]
    public IActionResult CheckPermission()
    {
        var userPermission = HttpContext.Session.GetString("UserPermission");
        if (userPermission != null)
            return Ok(int.Parse(userPermission));
        else return Ok(0);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("UserId");
        return Ok("Logged out");
    }


    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        User? user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null)
        {
            return NotFound($"User with email {request.Email} not found.");
        }

        await _emailService.SendEmailAsync(request.Email, "MikuGame Account Password",
                                           "Your password is: " + HashUtility.Unhash(user.PasswordHash));

        return Ok("Password has been sent to your email.");
    }
}