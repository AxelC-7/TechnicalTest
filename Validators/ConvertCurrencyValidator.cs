using FluentValidation;
using TechnicalTest.Application.CurrencyConversion;

namespace TechnicalTest.Validators;

public class ConvertCurrencyValidator : AbstractValidator<ConvertCurrencyCommand>
{
    public ConvertCurrencyValidator()
    {
        RuleFor(x => x.FromCurrencyCode)
            .NotEmpty()
            .MaximumLength(3);

        RuleFor(x => x.ToCurrencyCode)
            .NotEmpty()
            .MaximumLength(3);

        RuleFor(x => x.Amount)
            .GreaterThan(0);
    }
}