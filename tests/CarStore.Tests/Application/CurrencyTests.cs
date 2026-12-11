using CarStore.Application;
using Xunit;

namespace CarStore.Tests.Application;

public class CurrencyTests
{
    [Fact]
    public void ConvertPrice_MultipliesByRate()
    {
        var currency = new Currency("SEK", 10m, UsesKilometers: true);

        Assert.Equal(1000m, currency.ConvertPrice(100m));
    }

    [Fact]
    public void ConvertMileage_Kilometers_ConvertsFromMiles()
    {
        var currency = new Currency("SEK", 10m, UsesKilometers: true);

        Assert.Equal(160.9344m, currency.ConvertMileage(100));
    }

    [Fact]
    public void ConvertMileage_Miles_ReturnsUnchanged()
    {
        var currency = new Currency("USD", 1m, UsesKilometers: false);

        Assert.Equal(100m, currency.ConvertMileage(100));
    }
}
