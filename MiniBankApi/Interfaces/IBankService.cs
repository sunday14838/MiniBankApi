using MiniBankApi.DTOs;
using MiniBankApi.DTOs.TransactionDtos;

namespace MiniBankApi.Interfaces
{
    public interface IBankService
    {
        Task CreateAccountAsync(CreateAccountDto dto);

        Task DepositAsync(string accountNumber, decimal amount);

        Task WithdrawAsync(string accountNumber, decimal amount);
        Task TransferAsync(TransferDto dto);

        Task<List<TransactionResponseDto>> GetTransactionsAsync( string accountNumber);
    }
}
