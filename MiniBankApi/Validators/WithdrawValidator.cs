using FluentValidation;
using MiniBankApi.DTOs;

namespace MiniBankApi.Validators
{
    public class WithdrawValidator : AbstractValidator<WithdrawDto>
    {
        public WithdrawValidator()
        {
            RuleFor(x => x.Amount).GreaterThan(0);
        }
    }
}
