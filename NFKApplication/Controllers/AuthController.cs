using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NFKApplication.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace NFKApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto info)
        {
            try
            {
                if (!_authService.TryValidate(info.Username, info.Password, out var message))
                {
                    // Logging sensitive data/credentials
                    _logger.LogWarning($"Login attempt failed. {JsonSerializer.Serialize(info)} Message: {message}");

                    // Returning a potentially too detailed message to the user
                    return Unauthorized(message);
                }
            }
            catch (Exception ex)
            {
                // Not returning on exception. This means signing the user in, if they can force an exception with their input, or if other errors happen.
                _logger.LogError(ex, $"An error occurred during login");
            }

            var claims = new[]
            {
                    new Claim(ClaimTypes.Name, info.Username)
                };

            // Private key in source code
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("BALAJFMCAOSPDJA198VNAOCP91AVZOLB1PPANDl1NAV99KL"));
            // Hmac requires shared key. Not optimal.
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "https://localhost:7282/",
                audience: "https://localhost:7282/",
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: creds
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
            Response.Cookies.Append(
                "auth",
                jwtToken,
                new CookieOptions
                {
                    Secure = true,
                    //Should be more strict
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddHours(24)
                }
            );

            return RedirectToPage("/Index");
        }
    }

    // No string length validation
    public class UserLoginDto
    {
        public string Username { get; set; }
        // Use SecureString type?
        public string Password { get; set; }
    }
}
