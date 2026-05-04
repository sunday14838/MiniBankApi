using FluentValidation;
using MiniBankApi.DTOs;

namespace MiniBankApi.Validators
{
    public class DepositValidator : AbstractValidator<DepositDto>
    {
        public DepositValidator()
        {
            RuleFor(x => x.Amount).GreaterThan(0);
        }
    }
}
