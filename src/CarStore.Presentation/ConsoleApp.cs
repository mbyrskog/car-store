using CarStore.Application;
using CarStore.Domain;

namespace CarStore.Presentation;

public sealed class ConsoleApp
{
    private readonly CarService _carService;
    private readonly CurrencyService _currencyService;

    private readonly ConsoleRenderer _renderer = new();

    private IReadOnlyList<Car> _allCars = [];
    private IReadOnlyList<Car> _visibleCars = [];

    private Currency _currency;
    private readonly List<string> _searchTerms = [];

    public ConsoleApp(CarService carService, CurrencyService currencyService)
    {
        _carService = carService;
        _currencyService = currencyService;
        _currency = currencyService.Default;
    }

    public async Task RunAsync()
    {
        try
        {
            _allCars = await _carService.GetAllCarsAsync(CancellationToken.None);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            _renderer.WriteColoredLine($"Could not load cars: {ex.Message}", ConsoleColor.Red);
            return;
        }

        _visibleCars = _allCars;

        _renderer.WriteColoredLine("Welcome to the CarStore", ConsoleColor.Cyan);

        var shouldRun = true;

        while (shouldRun)
        {
            _renderer.DisplayOptions();

            Console.Write("Enter an option: ");
            var key = Console.ReadKey(intercept: true).Key;
            Console.WriteLine();

            switch (key)
            {
                case ConsoleKey.D1:
                    PrintCars();
                    break;

                case ConsoleKey.D2:
                    Search();
                    break;

                case ConsoleKey.D3:
                    ChangeCurrency();
                    break;

                case ConsoleKey.D4:
                    ResetSearch();
                    break;

                case ConsoleKey.Q:
                case ConsoleKey.Escape:
                    shouldRun = false;
                    break;

                default:
                    _renderer.WriteColoredLine("Invalid option!", ConsoleColor.Red);
                    break;
            }
        }
    }

    private void PrintCars()
    {
        Console.Clear();

        if (_searchTerms.Count > 0)
        {
            _renderer.WriteColoredLine(
                $"Search: {string.Join(" > ", _searchTerms)} ({_visibleCars.Count} of {_allCars.Count} cars)",
                ConsoleColor.Green);
        }
        else
        {
            _renderer.WriteColoredLine($"All cars ({_allCars.Count})", ConsoleColor.Green);
        }

        _renderer.PrintCars(_visibleCars, _currency);
    }

    private void Search()
    {
        Console.Write("Search (brand, model, year, color, category, transmission, fuel; empty resets): ");
        var input = (Console.ReadLine() ?? string.Empty).Trim();

        if (input.Length == 0)
        {
            ResetSearch();
            return;
        }

        var matches = _carService.Search(_visibleCars, input);

        if (matches.Count == 0)
        {
            _renderer.WriteColoredLine("No cars matched.", ConsoleColor.Yellow);
            return;
        }

        _searchTerms.Add(input);
        _visibleCars = matches;
        PrintCars();
    }

    private void ResetSearch()
    {
        _searchTerms.Clear();
        _visibleCars = _allCars;
        Console.Clear();
        _renderer.WriteColoredLine("Search reset.", ConsoleColor.Green);
    }

    private void ChangeCurrency()
    {
        Console.WriteLine($"Available currencies: {string.Join(", ", _currencyService.Currencies)}");
        Console.Write("Enter currency: ");
        var input = (Console.ReadLine() ?? string.Empty).Trim();

        var currency = _currencyService.Find(input);

        if (currency is null)
        {
            _renderer.WriteColoredLine("Invalid currency. Keeping current selection.", ConsoleColor.Red);
            return;
        }

        _currency = currency;

        var distanceUnit = _currency.UsesKilometers ? "km" : "miles";
        _renderer.WriteColoredLine($"Currency set to {_currency.Code}. Mileage now in {distanceUnit}.", ConsoleColor.Green);
    }
}
