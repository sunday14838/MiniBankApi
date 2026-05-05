using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniBankApi.Data;
using MiniBankApi.DTOs.AuthDtos;
using MiniBankApi.Models;
using MiniBankApi.Services;

namespace MiniBankApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly PasswordService passwordService;
        private readonly ApplicationDbContext context;
        private readonly JwtService jwtService;
        private readonly IConfiguration config;

        public AuthController(PasswordService passwordService, ApplicationDbContext context, JwtService jwtService, IConfiguration config)
        {
            this.passwordService = passwordService;
            this.context = context;
            this.jwtService = jwtService;
            this.config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new AppUser
            {
                Username = dto.Username,
                Email = dto.Email
            };

            user.PasswordHash =
                passwordService.HashPassword(
                   user,
                   dto.Password);

            context.Users.Add(user);

            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user =
              context.Users
              .FirstOrDefault(
                 x => x.Email == dto.Email);

            if (user == null)
                return Unauthorized();

            if (!passwordService
                 .VerifyPassword(
                     user,
                     dto.Password))
                return Unauthorized();

            var token =
               jwtService.GenerateToken(
                  user,
                  config);

            return Ok(new { token });
        }
    }
}
