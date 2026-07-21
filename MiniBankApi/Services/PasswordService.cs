using Microsoft.AspNetCore.Identity;
using MiniBankApi.Interfaces;
using MiniBankApi.Models;

namespace MiniBankApi.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<AppUser> _hasher = new();

        public string HashPassword(
           AppUser user,
           string password)
        {
            return _hasher.HashPassword(
               user,
               password);
        }

        public bool VerifyPassword(
           AppUser user,
           string password)
        {
            var result =
              _hasher.VerifyHashedPassword(
                  user,
                  user.PasswordHash,
                  password);

            return result == PasswordVerificationResult.Success;
        }
    }
}
