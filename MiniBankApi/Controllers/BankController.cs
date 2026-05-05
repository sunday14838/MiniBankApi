using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniBankApi.DTOs;
using MiniBankApi.Interfaces;

namespace MiniBankApi.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    [Authorize]
    public class BankController : ControllerBase
    {
        private readonly IBankService _service;

        public BankController(
           IBankService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult>
           CreateAccount(CreateAccountDto dto)
        {
            await _service.CreateAccountAsync(dto);

            return Ok("Account created");
        }

        [HttpPost("{accountNumber}/deposit")]
        public async Task<IActionResult> Deposit(string accountNumber, DepositDto dto)
        {
            await _service.DepositAsync(
                 accountNumber,
                 dto.Amount);

            return Ok();
        }

        [HttpPost("{accountNumber}/withdraw")]
        public async Task<IActionResult> Withdraw( string accountNumber, WithdrawDto dto)
        {
            await _service.WithdrawAsync(
               accountNumber,
               dto.Amount);

            return Ok("Withdrawal successful");
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer(TransferDto dto)
        {
            await _service.TransferAsync(dto);

            return Ok("Transfer successful");
        }

        [HttpGet("{accountNumber}/transactions")]
        public async Task<IActionResult> GetTransactions(string accountNumber)
        {
            var result = await _service.GetTransactionsAsync(accountNumber);

            return Ok(result);
        }
    }

}
