namespace MiniBankApi.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; }

        public DateTime DateCreated { get; set; }
           = DateTime.UtcNow;


        public int BankAccountId { get; set; }
        public BankAccount BankAccount { get; set; }
    }
}
