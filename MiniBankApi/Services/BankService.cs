using MiniBankApi.DTOs;
using MiniBankApi.DTOs.TransactionDtos;
using MiniBankApi.Exceptions;
using MiniBankApi.Interfaces;
using MiniBankApi.Models;

namespace MiniBankApi.Services
{
    public class BankService : IBankService
    {
        private readonly IBankRepository _repo;

        public BankService(
           IBankRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateAccountAsync(
           CreateAccountDto dto)
        {
            var account = new BankAccount
            {
                AccountName = dto.AccountName,
                AccountNumber =
                  Guid.NewGuid()
                  .ToString()
                  .Substring(0, 10),

                Balance = dto.InitialDeposit
            };

            await _repo.CreateAccountAsync(account);

            await _repo.SaveChangesAsync();
        }

        public async Task DepositAsync(
            string accountNumber,
            decimal amount)
        {
            var account =
             await _repo.GetByAccountNumberAsync(
                 accountNumber);

            if (account == null)
                throw new NotFoundException("Account not found");

            account.Balance += amount;

            account.Transactions.Add(
                new Transaction
                {
                    Amount = amount,
                    TransactionType = "Deposit"
                });

            await _repo.SaveChangesAsync();
        }

        public async Task WithdrawAsync(string accountNumber, decimal amount)
        {
            var account =
       await _repo.GetByAccountNumberAsync(
           accountNumber);

            if (account == null)
                throw new NotFoundException(
                    "Account not found");

            if (amount > account.Balance)
                throw new InsufficientFundsException(
                   "Insufficient funds");


            account.Balance -= amount;

            account.Transactions.Add(
               new Transaction
               {
                   Amount = amount,
                   TransactionType = "Withdrawal"
               });

            await _repo.SaveChangesAsync();
        }

        public async Task TransferAsync(TransferDto dto)
        {
            await _repo.BeginTransactionAsync();

            try
            {
                var sender =
                  await _repo.GetByAccountNumberAsync(
                       dto.FromAccount);

                var receiver =
                  await _repo.GetByAccountNumberAsync(
                       dto.ToAccount);


                if (sender == null || receiver == null)
                    throw new NotFoundException(
                       "Account not found");


                if (sender.Balance < dto.Amount)
                    throw new InsufficientFundsException(
                       "Insufficient funds");


                sender.Balance -= dto.Amount;

                receiver.Balance += dto.Amount;


                sender.Transactions.Add(
                   new Transaction
                   {
                       Amount = dto.Amount,
                       TransactionType =
                          $"Transfer To {receiver.AccountNumber}"
                   });

                receiver.Transactions.Add(
                   new Transaction
                   {
                       Amount = dto.Amount,
                       TransactionType =
                        $"Transfer From {sender.AccountNumber}"
                   });

                await _repo.SaveChangesAsync();

                await _repo.CommitTransactionAsync();
            }
            catch
            {
                await _repo.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<List<TransactionResponseDto>> GetTransactionsAsync(string accountNumber)
        {
            var account = await _repo.GetByAccountNumberAsync(accountNumber);

            if (account == null)
                throw new NotFoundException(
                   "Account not found");


            var history = account.Transactions
               .OrderByDescending(t => t.DateCreated)
               .Select(t => new TransactionResponseDto
               {
                   Amount = t.Amount,
                   TransactionType = t.TransactionType,
                   DateCreated = t.DateCreated
               })
               .ToList();

            return history;
        }
    }
}
