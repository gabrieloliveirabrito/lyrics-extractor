using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Whisper.net;
using Whisper.net.Ggml;

namespace LyricsExtractor.Services;

public class WhisperService(ILogger<WhisperService> logger, IModelStorage modelStorage) : IWhisperService
{
    public List<GgmlType> ListModels()
    {
        return Enum.GetValues<GgmlType>().ToList();
    }

    public async Task DownloadModelAsync(GgmlType model, IProgress<DownloadProgress> progress, CancellationToken cancellationToken = default)
    {
        if (modelStorage.Exists(model))
        {
            logger.LogInformation("Model {modelName} already downloaded", model);
            return;
        }

        var filePath = modelStorage.GetFilePath(model);
        var directoryPath = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        using var downloadStream = await WhisperGgmlDownloader.Default.GetGgmlModelAsync(model, QuantizationType.NoQuantization, cancellationToken);
        AnsiConsole.WriteLine(downloadStream.GetType().FullName);
        using var fileStream = File.Create(filePath);

        var buffer = new byte[10 * 1024];
        var bytesRead = 0;
        var downloadedBytes = 0;
        var firstRead = true;

        do
        {
            bytesRead = await downloadStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
            if (firstRead)
            {
                AnsiConsole.WriteLine($"{bytesRead}");
                firstRead = false;
            }
            
            downloadedBytes += bytesRead;
            await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);

            progress?.Report(new DownloadProgress(downloadedBytes, 0));
        }
        while (bytesRead > 0);
        
        AnsiConsole.WriteLine($"Downloaded: {downloadedBytes:n0} bytes");
    }
}