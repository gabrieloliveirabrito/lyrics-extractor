using System.ComponentModel;
using LyricsExtractor.Contracts;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Cli;

namespace LyricsExtractor.Commands.Models;

[Description("List the Whisper models")]
public class ListModelsCommand(IWhisperService whisperService, ILogger<ListModelsCommand> logger) : AsyncCommand<ListModelsCommand.Settings>
{
    public class Settings : CommandSettings
    {
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        logger.LogInformation("Listing models");

        var models = whisperService.ListModels();

        var table = new Table();
        table.DoubleBorder().Title("Whisper models").Caption("List all available Whisper models and their details");

        table.AddColumns("Model name", "File path");
        table.AddColumn("Size", c => c.Centered());
        table.AddColumn("Installed", c => c.Centered());

        foreach (var model in models)
        {
            var filePath = whisperService.GetModelPath(model);
            var installed = File.Exists(filePath);
            var fileSize =  installed ? new FileInfo(filePath).Length.ToString() : "N/A";

            table.AddRow(model.ToString(), filePath, fileSize, installed ? "✓" : "╳");
        }

        AnsiConsole.Write(table);
        return 0;
    }
}