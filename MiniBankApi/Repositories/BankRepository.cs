using Microsoft.EntityFrameworkCore;
using MiniBankApi.Data;
using MiniBankApi.Interfaces;
using MiniBankApi.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace MiniBankApi.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        public BankRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAccountAsync(
           BankAccount account)
        {
            await _context.Accounts.AddAsync(account);
        }

        public async Task<BankAccount>
           GetByAccountNumberAsync(
           string accountNumber)
        {
            return await _context.Accounts
                 .Include(a => a.Transactions)
                 .FirstOrDefaultAsync(a =>
                   a.AccountNumber == accountNumber);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction =
               await _context.Database
                   .BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _transaction.CommitAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            await _transaction.RollbackAsync();
        }
    }
}
