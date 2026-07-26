using LyricsExtractor.Commands.Extract;
using LyricsExtractor.Commands.Models;
using LyricsExtractor.Contracts;
using LyricsExtractor.DI;
using LyricsExtractor.Services;
using LyricsExtractor.Settings;
using LyricsExtractor.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Cli;

var cancellationTokenSource = new CancellationTokenSource();
var cancellationToken = cancellationTokenSource.Token;

Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cancellationTokenSource.Cancel();

    AnsiConsole.WriteLine("[yellow]Exiting...[/]");
};

var services = new ServiceCollection();
services.AddLogging(options => {
    options.AddConsole();
});

services.AddSingleton<IFFMPEGService, FFMPEGService>();
services.AddSingleton<IWhisperService, WhisperService>();
services.AddSingleton<IModelStorage, ModelStorage>();


var registrar = new TypeRegistrar(services);
var app = new CommandApp(registrar);

app.Configure(config => {    
    config.PropagateExceptions();
    config.UseAssemblyInformationalVersion();

    config.UseStrictParsing();
    config.SetExceptionHandler((ex, resolver) => {
        AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths);

        return -1;
    });

    config.AddBranch<ExtractSettings>("extract", extract => {
        extract.SetDescription("Extract the lyrics or a WAV file from a media");

        extract.AddCommand<ExtractWAVCommand>("wav");
        extract.AddCommand<ExtractLyricsCommand>("lyrics");
    });

    config.AddBranch<CommandSettings>("model", model => {
        model.SetDescription("Manage the Whisper models");

        model.AddCommand<ListModelsCommand>("list");
        model.AddCommand<DownloadModelCommand>("download");
        model.AddCommand<RemoveModelCommand>("remove");
    });
});

await app.RunAsync(args, cancellationToken);