namespace TechnicalTest.Application.CurrencyConversion;

public record ConvertCurrencyCommand(
    string FromCurrencyCode,
    string ToCurrencyCode,
    decimal Amount
);