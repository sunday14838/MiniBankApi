using Microsoft.EntityFrameworkCore;
using MiniBankApi.Models;

namespace MiniBankApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<BankAccount> Accounts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<AppUser> Users { get; set; }

    }
}
