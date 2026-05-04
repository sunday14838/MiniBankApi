namespace MiniBankApi.DTOs.TransactionDtos
{
    public class TransactionResponseDto
    {
        public decimal Amount { get; set; }

        public string TransactionType { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
