using Xunit;

namespace CurrencyApi.Tests;

public class CurrencyConverterTests
{
    [Fact]
    public void Convert_SameCurrency_ReturnsSameAmount()
    {
        Assert.Equal(100m, CurrencyConverter.Convert(100m, "USD", "USD"));
    }

    [Fact]
    public void Convert_UsdToEur_UsesRate()
    {
        // 100 USD * 0.92 = 92.00 EUR
        Assert.Equal(92.00m, CurrencyConverter.Convert(100m, "USD", "EUR"));
    }

    [Fact]
    public void Convert_IsCaseInsensitive()
    {
        Assert.Equal(
            CurrencyConverter.Convert(50m, "USD", "GBP"),
            CurrencyConverter.Convert(50m, "usd", "gbp"));
    }

    [Fact]
    public void Convert_RoundTrip_IsApproximatelyStable()
    {
        decimal eur = CurrencyConverter.Convert(100m, "USD", "EUR");
        decimal backToUsd = CurrencyConverter.Convert(eur, "EUR", "USD");
        Assert.InRange(backToUsd, 99.5m, 100.5m);
    }

    [Fact]
    public void Convert_NegativeAmount_Throws()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => CurrencyConverter.Convert(-1m, "USD", "EUR"));
    }

    [Fact]
    public void Convert_UnsupportedCurrency_Throws()
    {
        Assert.Throws<System.ArgumentException>(() => CurrencyConverter.Convert(10m, "USD", "XYZ"));
    }
}
