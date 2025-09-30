using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Shiftify.Models;

namespace Shiftify.Data
{
    public class TokenService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        public TokenService(IConfiguration config, AppDbContext db) { _config = config; _db = db; }

        public string CreateAccessToken(User user)
        {
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Role, user.Role.ToString()) };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "ReplaceWithAStrongKey123!" ));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddMinutes(60), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public RefreshToken CreateRefreshToken(int userId)
        {
            var rt = new RefreshToken { Token = Guid.NewGuid().ToString(), Expires = DateTime.UtcNow.AddDays(30), UserId = userId };
            _db.RefreshTokens.Add(rt);
            _db.SaveChanges();
            return rt;
        }
    }
}
