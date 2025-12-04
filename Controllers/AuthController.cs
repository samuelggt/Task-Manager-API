using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // POST: /api/auth/login
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);

            if (user == null)
                return Unauthorized("Email o contraseña incorrectos.");

            // En la base de datos se almacenan las contraseñas hasheadas. Como yo las inicialicé
            // directamente, no tengo acceso a las "originales", por lo que para el login comparamos
            // con la que se solicita.
            if (user.PasswordHash != request.Password)
                return Unauthorized("Email o contraseña incorrectos.");

            // Realmente en el caso real se sigue el siguiente proceso:
            // El usuario crea una contraseña, la hasheamos y almacenamos el hash
            // en la base de datos. Para el login, el usuario manda su contraseña
            // y comprobamos que su hash es el mismo que el almacenado.
            
            // El código a implementar en este caso sería:
            // if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                // return Unauthorized("Email o contraseña incorrectos.");

            var token = GenerateJwtToken(user);

            return Ok(new LoginResponse
            {
                Token = token,
                Name = user.Name,
                Role = user.Role
            });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var keyString = jwtSettings["Key"];
            if (string.IsNullOrEmpty(keyString))
                throw new InvalidOperationException("JWT Key no está configurada.");
            var key = Encoding.UTF8.GetBytes(keyString);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim("name", user.Name),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
