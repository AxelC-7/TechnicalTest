using FluentValidation;
using TechnicalTest.Application.Currencies.Commands;

namespace TechnicalTest.Validators;

public class CreateCurrencyValidator : AbstractValidator<CreateCurrencyCommand>
{
    public CreateCurrencyValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(3);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.RateToBase)
            .GreaterThan(0);
    }
}