using MiniBankApi.DTOs.AuthDtos;

namespace MiniBankApi.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Login(LoginDto dto);
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    }
}
