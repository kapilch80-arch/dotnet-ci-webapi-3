using CurrencyApi;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "CurrencyApi is running. Try /health, /currencies or /convert?amount=100&from=USD&to=EUR");
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/currencies", () => Results.Ok(CurrencyConverter.SupportedCurrencies));

app.MapGet("/convert", (decimal amount, string from, string to) =>
{
    if (amount < 0)
    {
        return Results.BadRequest("amount must be non-negative");
    }

    if (!CurrencyConverter.IsSupported(from) || !CurrencyConverter.IsSupported(to))
    {
        return Results.BadRequest("from/to must be one of: " + string.Join(", ", CurrencyConverter.SupportedCurrencies));
    }

    decimal result = CurrencyConverter.Convert(amount, from, to);
    return Results.Ok(new { amount, from, to, result });
});

app.Run();
