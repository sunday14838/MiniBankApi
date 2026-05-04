using FluentValidation;
using MiniBankApi.DTOs;

namespace MiniBankApi.Validators
{
    public class TransferValidator : AbstractValidator<TransferDto>
    {
        public TransferValidator()
        {
            RuleFor(x => x.FromAccount).NotEmpty();

            RuleFor(x => x.ToAccount).NotEmpty();

            RuleFor(x => x.Amount).GreaterThan(0);

            RuleFor(x => x).Must(x => !string.IsNullOrWhiteSpace(x.FromAccount) &&
               !x.FromAccount.Trim().Equals(x.ToAccount?.Trim(), StringComparison.OrdinalIgnoreCase))
                .WithMessage("Cannot transfer to same account");


            //RuleFor(x => x).Must(x => x.FromAccount.Trim().Equals(x.ToAccount.Trim(), StringComparison.OrdinalIgnoreCase))
            // .WithMessage(
            //  "Cannot transfer to same account");

            //RuleFor(x => x).Must(x => x.FromAccount != x.ToAccount)
            //  .WithMessage(
            //   "Cannot transfer to same account");
        }
    }
}