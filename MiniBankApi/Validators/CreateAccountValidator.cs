using FluentValidation;
using MiniBankApi.DTOs;

namespace MiniBankApi.Validators
{
    public class CreateAccountValidator : AbstractValidator<CreateAccountDto>
    {
        public CreateAccountValidator()
        {
            RuleFor(x => x.AccountName).NotEmpty().MinimumLength(3);

            RuleFor(x => x.InitialDeposit).GreaterThan(0);
        }
    }
}
