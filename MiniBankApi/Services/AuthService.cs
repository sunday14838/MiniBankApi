using MiniBankApi.DTOs.AuthDtos;
using MiniBankApi.Exceptions;
using MiniBankApi.Interfaces;
using MiniBankApi.Models;
using MiniBankApi.Repositories;

namespace MiniBankApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly IPasswordService passwordService;
        private readonly IJwtService jwtService;
        private readonly IConfiguration configuration;

        public AuthService(IUserRepository userRepository, IPasswordService passwordService, IJwtService jwtService, IConfiguration configuration)
        {
            this.userRepository = userRepository;
            this.passwordService = passwordService;
            this.jwtService = jwtService;
            this.configuration = configuration;
        }

        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new UnauthorizedAccessException("Invalid email.");

            if (!passwordService
                 .VerifyPassword(
                     user,
                     dto.Password))
                throw new UnauthorizedAccessException("Invalid password.");

            var token =
               jwtService.GenerateToken(
                  user,
                  configuration);

            return new AuthResponseDto
            {
                Token = token,
            };

        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await userRepository.GetByEmailAsync(dto.Email) != null)
                throw new BadRequestException("Email already exists.");

            if (await userRepository.GetByUsernameAsync(dto.Username) != null)
                throw new BadRequestException("Username already exists.");

            var user = new AppUser
            {
                Username = dto.Username,
                Email = dto.Email
            };

            user.PasswordHash = passwordService.HashPassword(user, dto.Password);

            await userRepository.CreateUserAsync(user);

            var message = new AuthResponseDto
            {
                Message = "Registration Successful"
            };

            return message;
        }
    }
}
