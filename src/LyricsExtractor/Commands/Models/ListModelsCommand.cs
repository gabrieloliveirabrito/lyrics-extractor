using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Extensions;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Cli;

namespace LyricsExtractor.Commands.Models;

[Description("List the Whisper models")]
public class ListModelsCommand(IWhisperService whisperService, IModelStorage modelStorage, ILogger<ListModelsCommand> logger) : Command<ListModelsCommand.Settings>
{
    public class Settings : CommandSettings
    {
    }

    protected override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        logger.LogInformation("Listing models");

        var models = whisperService.ListModels();

        var table = new Table();
        table.RoundedBorder()
        .Title("Whisper models");

        table.AddColumns("Model name", "File path");
        table.AddColumn("Size", c => c.Centered());
        table.AddColumn("Installed", c => c.Centered());

        foreach (var model in models)
        {
            var filePath = modelStorage.GetFilePath(model);
            var installed = File.Exists(filePath);
            var fileSize =  installed ? new FileInfo(filePath).Length.ToReadableSize() : "N/A";

            table.AddRow(new Text(model.ToString()), new Text(filePath, new Style(decoration: Decoration.Bold)), new Text(fileSize),  new Markup(installed ? ":check_mark_button:" : ":cross_mark:"));
        }

        AnsiConsole.Write(table);
        return 0;
    }
}