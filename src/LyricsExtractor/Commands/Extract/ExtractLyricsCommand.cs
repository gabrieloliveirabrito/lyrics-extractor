using System.ComponentModel;
using LyricsExtractor.Settings;
using Spectre.Console.Cli;

namespace LyricsExtractor.Commands.Extract;

[Description("Extract the lyrics from a audio file")]
public class ExtractLyricsCommand : AsyncCommand<ExtractLyricsCommand.Settings>
{
    public class Settings : ExtractSettings
    {
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        return 0;
    }
}