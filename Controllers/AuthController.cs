using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using InsurancePOC.API.Models;

namespace InsurancePOC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // ✅ In-memory users with roles
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Username = "admin", Password = "admin123", Role = "Admin" },
            new User { Id = 2, Username = "user", Password = "user123", Role = "User" }
        };

        // ✅ LOGIN API
        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginUser)
        {
            if (loginUser == null)
                return BadRequest("No data received");

            var user = users.FirstOrDefault(u =>
                u.Username!.Trim().ToLower() == loginUser.Username!.Trim().ToLower() &&
                u.Password!.Trim() == loginUser.Password!.Trim());

            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = GenerateToken(user);

            return Ok(new { token });
        }

        // ✅ ✅ JWT TOKEN GENERATION (FINAL FIXED — NO CONFLICT)
        private string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("THIS_IS_MY_SUPER_SECRET_KEY_1234567890"));

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            // ✅ IMPORTANT: FULL NAME USED → NO CONFLICT
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim(
                    System.Security.Claims.ClaimTypes.Name,
                    user.Username ?? ""
                ),
                new System.Security.Claims.Claim(
                    System.Security.Claims.ClaimTypes.Role,
                    user.Role ?? ""
                )
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
