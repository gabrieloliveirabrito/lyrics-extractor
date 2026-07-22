using LyricsExtractor.Contracts;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Whisper.net;
using Whisper.net.Ggml;

namespace LyricsExtractor.Services;

public class WhisperService(ILogger<WhisperService> logger) : IWhisperService
{
    public string GetModelPath(GgmlType ggml)
    {
        var fileName = $"{ggml}.ggml";
        var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LyricsExtractor", "Models", fileName);

        return filePath;
    }

    public List<GgmlType> ListModels()
    {
        return Enum.GetValues<GgmlType>().ToList();
    }

    public async Task DownloadModelAsync(string modelName, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<GgmlType>(modelName, out var model))
        {
            throw new InvalidOperationException($"Invalid model name: {modelName}");
        }

        var filePath = GetModelPath(model);
        if (File.Exists(filePath))
        {
            logger.LogInformation("Model already downloaded to {FilePath}", filePath);
            return;
        }

        await AnsiConsole.Progress().Columns([
            new TaskDescriptionColumn(),
            new RemainingTimeColumn(),
            new ProgressBarColumn(),
            new PercentageColumn(),
            new ElapsedTimeColumn(),
            new SpinnerColumn()
        ]).StartAsync(async ctx => {
            using var downloadStream = await WhisperGgmlDownloader.Default.GetGgmlModelAsync(model, QuantizationType.NoQuantization, cancellationToken);
            using var fileStream = File.Create(filePath);

            var totalLength = downloadStream.Length;

            var task = ctx.AddTask("Downloading model", new ProgressTaskSettings {
                MaxValue = totalLength,
            });

            var buffer = new byte[10 * 1024 * 1024];
            var bytesRead = 0;

            while ((bytesRead = await downloadStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);

                task.Increment(bytesRead);
            }
        });

        AnsiConsole.WriteLine($"[green]Model downloaded to {filePath}[/]");
    }
}