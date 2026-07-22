using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Settings;
using Spectre.Console.Cli;

namespace LyricsExtractor.Commands.Models;

[Description("Download a Whisper model to application data")]
public class DownloadModelCommand(IWhisperService whisperService) : AsyncCommand<DownloadModelCommand.Settings>
{
    public class Settings : CommonSettings
    {
        [CommandOption("-m|--model-name <name>", isRequired: true)]
        public required string ModelName { get; set; }
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        await whisperService.DownloadModelAsync(settings.ModelName, cancellationToken);

        return 0;
    }
}