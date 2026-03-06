using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Vorobev.Data;
using Vorobev.Models;
using Vorobev.Models.Auth;
using Vorobev.Services;

namespace Vorobev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtTokenService _tokenService;

        public AuthController(AppDbContext context, IJwtTokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
        {
            try
            {
                var existingUser = await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (existingUser != null)
                {
                    return BadRequest(new { message = "Пользователь с таким email уже существует" });
                }

                var user = new AppUser
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
                };

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();

                var token = _tokenService.GenerateToken(user);

                var response = new AuthResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера", error = ex.Message });
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            try
            {      
                var user = await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (user == null)
                {
                    return Unauthorized(new { message = "Неверный email или пароль" });
                }

                bool validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
                if (!validPassword)
                {
                    return Unauthorized(new { message = "Неверный email или пароль" });
                }

                var token = _tokenService.GenerateToken(user);

                var response = new AuthResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Token = token,
                    Expiration = DateTime.Now.AddMinutes(60)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера", error = ex.Message });
            }
        }
    }
}