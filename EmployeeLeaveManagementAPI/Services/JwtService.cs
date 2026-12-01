using EmployeeLeaveManagementAPI.Interfaces.Services;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeLeaveManagementAPI.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(string username, string role)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            Console.WriteLine($"JWT Key: {jwtKey}");
            Console.WriteLine($"JWT Issuer: {issuer}");
            Console.WriteLine($"JWT Audience: {audience}");

            if (string.IsNullOrEmpty(jwtKey))
                throw new Exception("Jwt:Key is missing in appsettings.json");

            if (string.IsNullOrEmpty(issuer))
                throw new Exception("Jwt:Issuer is missing in appsettings.json");

            if (string.IsNullOrEmpty(audience))
                throw new Exception("Jwt:Audience is missing in appsettings.json");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}