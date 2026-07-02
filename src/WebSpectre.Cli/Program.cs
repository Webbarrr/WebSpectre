using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;
using WebSpectre.Cli.DependencyWiring;
using WebSpectre.Cli.Enums;

namespace WebSpectre.Cli;

internal class Program
{
    private static async Task<int> Main(string[] args)
    {
        var services = new ServiceCollection();

        var registrar = new TypeRegistrar(services);
        var app = new CommandApp(registrar);

        app.Configure(config =>
        {
            config.PropagateExceptions();
            config.ConfigureCommands();
        });

        try
        {
            return await app.RunAsync(args);
        }
        catch (OperationCanceledException)
        {
            AnsiConsole.MarkupLine("\n[yellow]Operation aborted by user.[/]");
            return CliStatusCodes.OperationCancelled.ToExitCode();
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
            return CliStatusCodes.Failure.ToExitCode();
        }
    }
}