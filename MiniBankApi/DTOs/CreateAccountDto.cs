namespace MiniBankApi.DTOs
{
    public class CreateAccountDto
    {
        public string AccountName { get; set; }

        public decimal InitialDeposit { get; set; }
    }
}
