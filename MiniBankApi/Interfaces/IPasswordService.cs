using MiniBankApi.Models;

namespace MiniBankApi.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(AppUser user, string password);

        bool VerifyPassword(AppUser user, string password);
    }
}
