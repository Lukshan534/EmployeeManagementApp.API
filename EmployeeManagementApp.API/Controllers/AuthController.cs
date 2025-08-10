using EmployeeManagementApp.Application.DTOs;
using EmployeeManagementApp.Application.Services;
using EmployeeManagementApp.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly AuthService _authService;

        public AuthController(AppDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest("Username already exists");

            var user = new User
            {
                Username = dto.Username,
                Password = _authService.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Registered");
        }

        [HttpPost("UpdatePassword")]
        public IActionResult UpdatePassword(UpdatePasswordDto dto)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == dto.Username);
            if (user == null)
                return NotFound("User not found");

            if (!_authService.VerifyPassword(dto.CurrentPassword, user.Password))
                return BadRequest("Current password is incorrect");

            user.Password = _authService.HashPassword(dto.NewPassword);
            _context.SaveChanges();

            return Ok("Password updated successfully");
        }

        [HttpPost("ResetPassword")]
        public IActionResult ResetPassword(RegisterDto dto)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == dto.Username);
            if (user == null)
                return NotFound("User not found");

            user.Password = _authService.HashPassword(dto.Password);
            _context.SaveChanges();

            return Ok("Password has been reset successfully");
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == dto.Username);
            if (user == null || !_authService.VerifyPassword(dto.Password, user.Password))
                return Unauthorized("Invalid credentials");

            var accessToken = _authService.GenerateJwtToken(user);
            var refreshToken = _authService.GenerateRefreshToken();
            refreshToken.UserId = user.UserId;

            _context.RefreshTokens.Add(refreshToken);
            _context.SaveChanges();

            return Ok(new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] string refreshToken)
        {
            var existing = _context.RefreshTokens
                .FirstOrDefault(t => t.Token == refreshToken && !t.IsRevoked && t.Expires > DateTime.UtcNow);

            if (existing == null)
                return Unauthorized("Invalid refresh token");

            var user = _context.Users.Find(existing.UserId);
            if (user == null)
                return Unauthorized("User not found");

            // Revoke old token
            existing.IsRevoked = true;

            var newAccessToken = _authService.GenerateJwtToken(user);
            var newRefreshToken = _authService.GenerateRefreshToken();
            newRefreshToken.UserId = user.UserId;

            _context.RefreshTokens.Add(newRefreshToken);
            _context.SaveChanges();

            return Ok(new TokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token
            });
        }
    }
}
