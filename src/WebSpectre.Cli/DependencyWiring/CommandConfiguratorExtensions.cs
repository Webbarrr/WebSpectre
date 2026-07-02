using Spectre.Console.Cli;
using WebSpectre.Cli.Commands;

namespace WebSpectre.Cli.DependencyWiring;

public static class CommandConfiguratorExtensions
{
    public static void ConfigureCommands(this IConfigurator configurator)
    {
        configurator.RegisterWeatherForecastCommand();
    }

    private static void RegisterWeatherForecastCommand(this IConfigurator configurator)
    {
        // Define your example arguments
        string[] examples =
        [
            "forecast",                     // Uses the default city (New York)
            "forecast --city \"London\"",   // Explicitly queries London
            "forecast -c Tokyo"             // Uses the short flag for Tokyo
        ];

        var command = configurator.AddCommand<WeatherForecastCommand>("forecast")
            .WithDescription("Get the weather forecast.");

        // Register each example with the command
        foreach (var example in examples)
        {
            command.WithExample(example);
        }
    }
}