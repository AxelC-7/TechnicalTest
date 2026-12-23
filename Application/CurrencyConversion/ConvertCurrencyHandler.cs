using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.CurrencyConversion;

public class ConvertCurrencyHandler
{
    private readonly AppDbContext _context;
    private readonly IValidator<ConvertCurrencyCommand> _validator;

    public ConvertCurrencyHandler(
        AppDbContext context,
        IValidator<ConvertCurrencyCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<decimal?> Handle(ConvertCurrencyCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var fromCode = command.FromCurrencyCode.Trim().ToUpperInvariant();
        var toCode = command.ToCurrencyCode.Trim().ToUpperInvariant();

        var fromCurrency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.Code == fromCode);

        var toCurrency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.Code == toCode);

        if (fromCurrency is null || toCurrency is null)
        {
            return null;
        }

        var amountInBase = command.Amount * fromCurrency.RateToBase;

        var convertedAmount = amountInBase / toCurrency.RateToBase;

        return convertedAmount;
    }
}