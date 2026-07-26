using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using LyricsExtractor.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using Whisper.net.Ggml;

namespace LyricsExtractor.Commands.Models;

[Description("Download a Whisper model to application data")]
public class DownloadModelCommand(IModelDownloader modelDownloader, IModelStorage modelStorage) : AsyncCommand<DownloadModelCommand.Settings>
{
    public class Settings : CommonSettings
    {
        [CommandArgument(0, "<name>")]
        [Description("The Whisper model name (see model list to get all names)")]
        public required GgmlType Model { get; set; }

        [CommandOption("-f|--force", isRequired: false)]
        [Description("Delete the model file if exists")]
        public bool Force { get; set; } = false;

        [CommandOption("--model-version <version>", isRequired: false)]
        [Description("Define the model version that used to download client")]
        [DefaultValue("v4")]
        public string ModelVersion { get; set; } = "v4";
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (!settings.Force && modelStorage.Exists(settings.Model))
        {
            AnsiConsole.MarkupLine("[yellow]The model file is already downloaded![/]");
            return 0;
        }

        await AnsiConsole.Progress().Columns([
            new TaskDescriptionColumn(),
            new ProgressBarColumn(),
            new PercentageColumn(),
            new TransferSpeedColumn(),
            new RemainingTimeColumn(),
            new DownloadedColumn(),
            new ElapsedTimeColumn(),
        ]).StartAsync(async ctx =>
        {
            var task = ctx.AddTask("Creating model file...");
            using var fileStream = modelStorage.Create(settings.Model, settings.Force);
            
            task.Description = "Downloading model...";
            task.MaxSamplesKept = 20;
            task.MaxSamplingAge = TimeSpan.FromMilliseconds(500);

            var progress = new Progress<DownloadProgress>(p => {
                task.MaxValue = p.TotalBytes;
                task.Value = p.DownloadedBytes;                
            });

            await modelDownloader.DownloadGgmlModelAsync(settings.Model, fileStream, progress, settings.ModelVersion, QuantizationType.NoQuantization, cancellationToken);
        });

        AnsiConsole.MarkupLine($"[green]Model downloaded[/]");

        return 0;
    }
}