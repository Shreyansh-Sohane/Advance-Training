using BCrypt.Net;
using Gym_App_Backend.data;
using Gym_App_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Gym_App_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthenticationController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == request.MobileNumber);
            if (existingUser != null)
                return BadRequest("User already exists with this email.");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var newUser = new User
            {
                HashedPassword = passwordHash,
                Username = request.Username,
                MobileNumber = request.MobileNumber
            };

            _context.Users.Add(newUser);
           
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {

            var user = await _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == request.MobileNumber);
            if (user == null)
                return Unauthorized("Invalid credentials.");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.HashedPassword);
            if (!isPasswordValid)
                return Unauthorized("Invalid credentials.");

            string token = GenerateJwtToken(user);


            return Ok(new
            {
                token,
                username = user.Username,
                userId = user.UserId
            });
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("mobile", user.MobileNumber)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Issuer"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class RegisterRequest
    {
        [Required]
        public required string MobileNumber { get; set; }

        [Required] 
        public required string Password { get; set; }

        [Required]
        public required string Username { get; set; }
    }

    public class LoginRequest
    {
        [Required]
        public required string MobileNumber { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
