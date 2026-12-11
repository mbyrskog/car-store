using CarStore.Application;
using CarStore.Domain;

namespace CarStore.Presentation;

public sealed class ConsoleRenderer
{
    private const int BrandWidth = 18;
    private const int ModelWidth = 13;
    private const int YearWidth = 6;
    private const int ColorWidth = 8;
    private const int CategoryWidth = 11;
    private const int TransmissionWidth = 14;
    private const int FuelWidth = 10;
    private const int MileageWidth = 7;
    private const int PowerWidth = 15;

    public void WriteColoredLine(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public void DisplayOptions()
    {
        var options = new[]
        {
            "1 - Show cars",
            "2 - Search",
            "3 - Change currency (also sets km/miles)",
            "4 - Reset search",
            "q / Esc - Quit"
        };

        foreach (var option in options)
        {
            WriteColoredLine(option, ConsoleColor.DarkYellow);
        }
    }

    public void PrintCars(IEnumerable<Car> cars, Currency currency)
    {
        WriteColoredLine(GetTableHeader(currency), ConsoleColor.DarkYellow);

        foreach (var car in cars)
        {
            Console.Write(car.Brand.PadRight(BrandWidth) + car.Model.PadRight(ModelWidth));
            Console.Write(car.Specs.Year.ToString().PadRight(YearWidth) + car.Specs.Color.PadRight(ColorWidth));
            Console.Write(car.Category.PadRight(CategoryWidth) + car.Specs.Transmission.PadRight(TransmissionWidth));
            Console.Write(car.Specs.Fuel.PadRight(FuelWidth));
            Console.Write($"{currency.ConvertMileage(car.Specs.Mileage):0}".PadRight(MileageWidth));
            Console.Write($"{car.Specs.Kilowatt} / {car.Specs.Horsepower}".PadRight(PowerWidth));
            Console.WriteLine($"{currency.ConvertPrice(car.Price):N0}");
        }
    }

    private string GetTableHeader(Currency currency)
    {
        var distanceLabel = currency.UsesKilometers ? "Km" : "Miles";

        return
            "Brand".PadRight(BrandWidth) +
            "Model".PadRight(ModelWidth) +
            "Year".PadRight(YearWidth) +
            "Color".PadRight(ColorWidth) +
            "Category".PadRight(CategoryWidth) +
            "Transmission".PadRight(TransmissionWidth) +
            "Fuel".PadRight(FuelWidth) +
            distanceLabel.PadRight(MileageWidth) +
            "Power (kW/hp)".PadRight(PowerWidth) +
            $"Price ({currency.Code})";
    }
}
