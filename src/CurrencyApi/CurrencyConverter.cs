namespace CurrencyApi;

/// <summary>
/// Currency conversion against fixed demo rates (USD base). Kept out of
/// Program.cs so it is unit-tested and analyzed by SonarCloud.
/// </summary>
public static class CurrencyConverter
{
    // Illustrative fixed rates: units of currency per 1 USD.
    private static readonly IReadOnlyDictionary<string, decimal> RatesPerUsd =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["USD"] = 1.00m,
            ["EUR"] = 0.92m,
            ["GBP"] = 0.79m,
            ["INR"] = 83.00m,
        };

    public static IReadOnlyCollection<string> SupportedCurrencies => (IReadOnlyCollection<string>)RatesPerUsd.Keys;

    public static bool IsSupported(string currency) =>
        !string.IsNullOrWhiteSpace(currency) && RatesPerUsd.ContainsKey(currency);

    /// <summary>Convert <paramref name="amount"/> from one currency to another.</summary>
    public static decimal Convert(decimal amount, string from, string to)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        if (!IsSupported(from))
        {
            throw new ArgumentException($"Unsupported currency: {from}", nameof(from));
        }

        if (!IsSupported(to))
        {
            throw new ArgumentException($"Unsupported currency: {to}", nameof(to));
        }

        decimal amountInUsd = amount / RatesPerUsd[from];
        decimal converted = amountInUsd * RatesPerUsd[to];
        return decimal.Round(converted, 2);
    }
}
