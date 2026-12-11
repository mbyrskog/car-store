using CarStore.Application;
using Xunit;

namespace CarStore.Tests.Application;

public class CurrencyServiceTests
{
    [Fact]
    public void Find_IgnoresCaseAndSpaces_AndRejectsUnknown()
    {
        var service = new CurrencyService();

        Assert.Equal("USD", service.Find("usd")?.Code);
        Assert.NotNull(service.Find(" sek "));
        Assert.Null(service.Find("eur"));
    }

    [Fact]
    public void UsesKilometers_TrueForSekAndDkk()
    {
        var service = new CurrencyService();

        Assert.True(service.Find("SEK")!.UsesKilometers);
        Assert.True(service.Find("dkk")!.UsesKilometers);
    }

    [Fact]
    public void UsesKilometers_FalseForUsdAndGbp()
    {
        var service = new CurrencyService();

        Assert.False(service.Find("USD")!.UsesKilometers);
        Assert.False(service.Find("GBP")!.UsesKilometers);
    }

    [Fact]
    public void Default_IsUsd()
    {
        var service = new CurrencyService();

        Assert.Equal("USD", service.Default.Code);
        Assert.Equal(1m, service.Default.Rate);
    }

    [Fact]
    public void Currencies_ListsAllSupported()
    {
        var service = new CurrencyService();

        Assert.Equal(new[] { "DKK", "GBP", "SEK", "USD" }, service.Currencies.Order());
    }
}
