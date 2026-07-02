using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;
using WebSpectre.Cli.Enums;

namespace WebSpectre.Cli.Commands;

public sealed class WeatherForecastCommand(IAnsiConsole console) : AsyncCommand<WeatherForecastCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        [CommandOption("-c|--city <CITY>")]
        [Description("The city for which to retrieve the weather forecast.")]
        public string City { get; set; } = "New York";
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        // 1. Show a nice loading spinner while "fetching" data
        await console.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("cyan bold"))
            .StartAsync($"Contacting meteorological satellites for [yellow]{settings.City}[/]...", async ctx =>
            {
                // Simulate network latency safely with the cancellation token
                await Task.Delay(1200, cancellationToken);
            });

        // Clear the spinner line and print a clean header rule
        console.WriteLine();
        console.Write(new Rule($"[bold skyblue1]24-Hour Forecast: {settings.City}[/]") { Justification = Justify.Left });
        console.WriteLine();

        // 2. Build a beautiful Spectre Table
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.SkyBlue1)
            .AddColumn(new TableColumn("[bold grey]Period[/]").Centered())
            .AddColumn(new TableColumn("[bold]Condition[/]"))
            .AddColumn(new TableColumn("[bold]Temp[/]").RightAligned())
            .AddColumn(new TableColumn("[bold blue]Precip %[/]").RightAligned());

        // Mocking some data—in a real app, you'd map your API response here
        table.AddRow("Morning", "[yellow]Sunny[/]", "68°F / 20°C", "0%");
        table.AddRow("Afternoon", "[gold1]Partly Cloudy[/]", "75°F / 24°C", "15% ");
        table.AddRow("Evening", "[deepskyblue1]Overcast[/]", "64°F / 18°C", "40% ");
        table.AddRow("Night", "[blue1]Showers[/]", "57°F / 14°C", "80% ");

        // 3. Render the table to the console
        console.Write(table);
        console.WriteLine();

        // A nice little summary panel at the bottom
        console.Write(new Panel("[italic grey]Tip: Pack an umbrella if you are heading out late tonight![/]")
            .BorderColor(Color.Grey)
            .Padding(1, 0, 1, 0));

        return CliStatusCodes.Success.ToExitCode();
    }
}