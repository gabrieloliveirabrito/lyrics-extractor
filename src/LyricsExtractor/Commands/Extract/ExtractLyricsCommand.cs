using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using Whisper.net.Ggml;

namespace LyricsExtractor.Commands.Extract;

[Description("Extract the lyrics from a audio file")]
public class ExtractLyricsCommand(IFFMPEGService fFMPEGService, IWhisperService whisperService) : AsyncCommand<ExtractLyricsCommand.Settings>
{
    public class Settings : ExtractSettings
    {
        [CommandOption("-m|--model <name>", isRequired: true)]
        [Description("The Whisper model name (see model list to get all names)")]
        public required GgmlType Model { get; set; }

        [CommandOption("-l|--lang <name>", isRequired: false)]
        [Description("The languages that model detects while process file")]
        public string[] Languages { get; set; } = [];
    }

    protected override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (!File.Exists(settings.InputPath))
        {
            AnsiConsole.MarkupLine("[red]The input file hasn't exists![/]");
            return 1;
        }

        var outputPath = string.IsNullOrEmpty(settings.OutputPath) ? Path.ChangeExtension(settings.InputPath, "lrc") : settings.OutputPath;
        if (File.Exists(outputPath))
        {
            AnsiConsole.MarkupLine("[yellow]The output file already exists![/]");
            return 2;
        }

        var outputDirectory = Path.GetDirectoryName(settings.OutputPath);
        if (!string.IsNullOrEmpty(outputDirectory) && !Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        string wavFilePath;
        if (Path.GetExtension(settings.InputPath) == ".wav")
        {
            wavFilePath = settings.InputPath;
        }
        else
        {
            wavFilePath = await fFMPEGService.ExtractWAVAsync(settings.InputPath, null, settings.Codec, settings.Channels, settings.SampleRate);
        }

        using var inputStream = File.OpenRead(wavFilePath);
        using var outputStream = new MemoryStream();

        await whisperService.ExtracyLyrics(inputStream, outputStream, settings.Model, settings.Languages, cancellationToken);

        await AnsiConsole.Status().StartAsync("Saving lyrics file...", async context =>
        {
            using var fileStream = File.Create(outputPath);
            outputStream.Position = 0;

            await outputStream.CopyToAsync(fileStream);
        });

        return 0;
    }
}