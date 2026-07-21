using Microsoft.EntityFrameworkCore;
using MiniBankApi.Data;
using MiniBankApi.Interfaces;
using MiniBankApi.Models;

namespace MiniBankApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext context;

        public UserRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task CreateUserAsync(AppUser user)
        {
             await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            
        }

        public Task<AppUser?> GetByEmailAsync(string email)
        {
            var userEmail = context.Users.FirstOrDefaultAsync(x => x.Email == email);
            return userEmail;
        }

        public async Task<AppUser?> GetByUsernameAsync(string username)
        {
            var userUsername = await context.Users.FirstOrDefaultAsync(x =>x.Username == username);
            return userUsername;
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }

    }
}
