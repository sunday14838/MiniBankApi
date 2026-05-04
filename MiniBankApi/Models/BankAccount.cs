
namespace MiniBankApi.Models
{
    public class BankAccount
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; }

        public string AccountName { get; set; }

        public decimal Balance { get; set; }

        public List<Transaction> Transactions
        { get; set; } = new();
    }
}
