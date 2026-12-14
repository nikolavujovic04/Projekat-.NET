using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services
{
    public class JwtTokenService : IJwtService
    {
        public string GenerateToken(string name, string role)
        {
            // Podaci o korisniku koji se upisuju u token
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Role, role),
            };

            // Token se potpisuje tajnim kljucem; isti kljuc server koristi za proveru (Program.cs)
            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ovojetajnikljuczamagacin1234567890123")),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(claims: claims,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
