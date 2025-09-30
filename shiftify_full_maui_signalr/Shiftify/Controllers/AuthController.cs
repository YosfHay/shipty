using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shiftify.Data;
using Shiftify.Models;
using System.Linq;

namespace Shiftify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokens;
        public AuthController(AppDbContext db, TokenService tokens) { _db = db; _tokens = tokens; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == dto.Email)) return BadRequest("Email in use");
            var user = new User { Name = dto.Name, Email = dto.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), Role = Role.Employee };
            _db.Users.Add(user); await _db.SaveChangesAsync();
            return Ok(new { user.Id, user.Name, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return Unauthorized();
            var access = _tokens.CreateAccessToken(user);
            var refresh = _tokens.CreateRefreshToken(user.Id);
            return Ok(new { access, refresh = refresh.Token, user = new { user.Id, user.Name, user.Email, user.Role } });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto dto)
        {
            var rt = await _db.RefreshTokens.SingleOrDefaultAsync(r => r.Token == dto.RefreshToken && r.Expires > DateTime.UtcNow);
            if (rt == null) return Unauthorized();
            var user = await _db.Users.FindAsync(rt.UserId);
            if (user == null) return Unauthorized();
            var access = _tokens.CreateAccessToken(user);
            return Ok(new { access });
        }
    }

    public class RegisterDto { public string Name { get; set; } = default!; public string Email { get; set; } = default!; public string Password { get; set; } = default!; }
    public class LoginDto { public string Email { get; set; } = default!; public string Password { get; set; } = default!; }
    public class RefreshDto { public string RefreshToken { get; set; } = default!; }
}
