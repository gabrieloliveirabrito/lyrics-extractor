using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Settings;
using Spectre.Console;
using Spectre.Console.Cli;

namespace LyricsExtractor.Commands.Extract;

[Description("Extract the WAV from a media")]
public class ExtractWAVCommand(IFFMPEGService ffmpegService) : AsyncCommand<ExtractWAVCommand.Settings>
{
    public class Settings : ExtractSettings
    {
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var outputPath = await ffmpegService.ExtractWAVAsync(settings.InputPath, settings.OutputPath, settings.Codec, settings.Channels, settings.SampleRate);

        if (string.IsNullOrEmpty(outputPath)) {
            throw new InvalidOperationException("Failed to extract WAV");
        }

        AnsiConsole.WriteLine($"WAV extracted to {outputPath}");

        return 0;
    }
}