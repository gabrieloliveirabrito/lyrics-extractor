using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using LyricsExtractor.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using Whisper.net.Ggml;

namespace LyricsExtractor.Commands.Models;

[Description("Download a Whisper model to application data")]
public class DownloadModelCommand(IWhisperService whisperService) : AsyncCommand<DownloadModelCommand.Settings>
{
    public class Settings : CommonSettings
    {
        [CommandArgument(0, "<name>")]
        [Description("The Whisper model name (see model list to get all names)")]
        public required GgmlType Model { get; set; }
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        await AnsiConsole.Progress().Columns([
            new TaskDescriptionColumn(),
            new RemainingTimeColumn(),
            new ProgressBarColumn(),
            new PercentageColumn(),
            new ElapsedTimeColumn(),
            new SpinnerColumn()
        ]).StartAsync(async ctx =>
        {
            var task = ctx.AddTask("Downloading model");
            var progress = new Progress<DownloadProgress>(p => {
                task.MaxValue = p.TotalBytes;
                task.Value = p.DownloadedBytes;
            });
            task.IsIndeterminate = true;

            await whisperService.DownloadModelAsync(settings.Model, progress, cancellationToken);
        });

        AnsiConsole.MarkupLine($"[green]Model downloaded[/]");

        return 0;
    }
}