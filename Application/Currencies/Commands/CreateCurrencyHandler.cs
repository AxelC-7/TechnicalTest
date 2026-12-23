using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Data;

namespace TechnicalTest.Application.Currencies.Commands;

public class CreateCurrencyHandler
{
    private readonly AppDbContext _context;
    private readonly IValidator<CreateCurrencyCommand> _validator;

    public CreateCurrencyHandler(
        AppDbContext context,
        IValidator<CreateCurrencyCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Currency> Handle(CreateCurrencyCommand command)
    {
        await _validator.ValidateAndThrowAsync(command);

        var code = command.Code.Trim().ToUpperInvariant();

        var currencyExists = await _context.Currencies
            .AnyAsync(c => c.Code == code);

        if (currencyExists)
        {
            throw new InvalidOperationException(
                "A currency with this code already exists."
            );
        }

        var currency = new Currency
        {
            Code = code,
            Name = command.Name.Trim(),
            RateToBase = command.RateToBase
        };

        _context.Currencies.Add(currency);

        await _context.SaveChangesAsync();

        return currency;
    }
}