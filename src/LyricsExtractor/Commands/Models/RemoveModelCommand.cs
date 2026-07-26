using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using LyricsExtractor.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using Whisper.net.Ggml;

namespace LyricsExtractor.Commands.Models;

[Description("Remove a installed Whisper model from application data")]
public class RemoveModelCommand(IModelStorage modelStorage) : Command<RemoveModelCommand.Settings>
{
    public class Settings : CommonSettings
    {
        [CommandArgument(0, "<name>")]
        [Description("The Whisper model name (see model list to get all names)")]
        public required GgmlType Model { get; set; }
    }

    protected override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (modelStorage.Delete(settings.Model))
        {
            return 0;
        }
        else
        {
            return 1;
        }
    }
}