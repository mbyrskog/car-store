namespace CarStore.Application;

public sealed class CurrencyService
{
    private static readonly Dictionary<string, Currency> All = new[]
    {
        new Currency("USD", 1m, UsesKilometers: false),
        new Currency("GBP", 0.7562m, UsesKilometers: false),
        new Currency("SEK", 10.0433m, UsesKilometers: true),
        new Currency("DKK", 6.6713m, UsesKilometers: true)
    }.ToDictionary(c => c.Code);

    public Currency Default => All["USD"];

    public IReadOnlyCollection<string> Currencies => All.Keys;

    public Currency? Find(string code) => All.GetValueOrDefault(code.Trim().ToUpperInvariant());
}
