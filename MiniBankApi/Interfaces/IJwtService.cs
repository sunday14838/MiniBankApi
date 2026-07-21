using MiniBankApi.Models;

namespace MiniBankApi.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(AppUser user, IConfiguration configuration);
    }
}
