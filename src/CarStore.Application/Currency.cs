namespace CarStore.Application;

public sealed record Currency(string Code, decimal Rate, bool UsesKilometers)
{
    private const decimal KmPerMile = 1.609344m;

    public decimal ConvertPrice(decimal usd) => usd * Rate;

    public decimal ConvertMileage(int miles) => UsesKilometers ? miles * KmPerMile : miles;
}
