namespace Order.Domain.ValueObjects.Money;

public static class MoneyRules
{
    private const int RequiredCurrencyLength = 3;
    public const string IsAmountPositiveErrorMessage = "Amount cannot be negative";
    public const string IsCurrencyNotEmptyErrorMessage = "Currency cannot be empty";
    public const string IsCurrencyValidLengthErrorMessage = "Currency must be a 3-letter ISO code";

    public static bool IsAmountPositive(decimal amount)
    {
        return amount >= 0;
    }

    public static bool IsCurrencyNotEmpty(string currency)
    {
        return !string.IsNullOrWhiteSpace(currency);
    }

    public static bool IsCurrencyValidLength(string currency)
    {
        return currency.Length == RequiredCurrencyLength;
    }
}
