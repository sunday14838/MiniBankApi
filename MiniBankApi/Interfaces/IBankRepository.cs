using MiniBankApi.Models;

namespace MiniBankApi.Interfaces
{
    public interface IBankRepository
    {
        Task CreateAccountAsync( BankAccount account);

        Task<BankAccount> GetByAccountNumberAsync( string accountNumber);

        Task SaveChangesAsync();
        Task BeginTransactionAsync();

        Task CommitTransactionAsync();

        Task RollbackTransactionAsync();
    }
}
