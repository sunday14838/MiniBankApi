using MiniBankApi.Models;

namespace MiniBankApi.Interfaces
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByEmailAsync(string email);

        Task<AppUser?> GetByUsernameAsync(string username);

        Task CreateUserAsync(AppUser user);

        Task SaveChangesAsync();
    }
}
