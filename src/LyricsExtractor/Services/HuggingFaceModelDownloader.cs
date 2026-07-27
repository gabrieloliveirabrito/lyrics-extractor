using LyricsExtractor.Commands.Models;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using LyricsExtractor.Settings;
using Microsoft.Extensions.Logging;
using Whisper.net.Ggml;

namespace LyricsExtractor.Services;

public class HuggingFaceModelDownloader(HttpClient client, ILogger<HuggingFaceModelDownloader> logger, DownloadModelCommand.Settings settings) : IModelDownloader
{
    public string GetModelName(GgmlType type)
    {
        return type switch
        {
            GgmlType.Tiny => "ggml-tiny",
            GgmlType.TinyEn => "ggml-tiny.en",
            GgmlType.Base => "ggml-base",
            GgmlType.BaseEn => "ggml-base.en",
            GgmlType.Small => "ggml-small",
            GgmlType.SmallEn => "ggml-small.en",
            GgmlType.Medium => "ggml-medium",
            GgmlType.MediumEn => "ggml-medium.en",
            GgmlType.LargeV1 => "ggml-large-v1",
            GgmlType.LargeV2 => "ggml-large-v2",
            GgmlType.LargeV3 => "ggml-large-v3",
            GgmlType.LargeV3Turbo => "ggml-large-v3-turbo",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    public string GetQuantizationSubDirectory(QuantizationType quantizationType)
    {
        return quantizationType switch
        {
            QuantizationType.NoQuantization => "classic",
            QuantizationType.Q4_0 => "q4_0",
            QuantizationType.Q4_1 => "q4_1",
            QuantizationType.Q5_0 => "q5_0",
            QuantizationType.Q5_1 => "q5_1",
            QuantizationType.Q8_0 => "q8_0",
            _ => throw new ArgumentOutOfRangeException(nameof(quantizationType), quantizationType, null)
        };
    }


    public string GetSileroVadModelName(SileroVadType type)
    {
        return type switch
        {
            SileroVadType.V5_1_2 => "ggml-silero-v5.1.2",
            SileroVadType.V6_2_0 => "ggml-silero-v6.2.0",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    public string GetOpenVinoManifestFileName(GgmlType type)
    {
        var modelName = GetModelName(type);
        return $"{modelName}-encoder.xml";
    }

    private async Task DownloadModelAsync(string url, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress, CancellationToken cancellationToken = default)
    {
        if (settings.Debug)
        {
            logger.LogDebug($"Downloading model from url {url}");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        var length = response.Content.Headers.ContentLength ?? throw new NullReferenceException("The Content-Length header hasn't been informed!");
#if NETSTANDARD
        var stream = await response.Content.ReadAsStreamAsync();
#else        
        var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
#endif

        byte[] buffer = new byte[bufferSize];
        int bytesRead = 0;
        long totalBytes = length;
        long downloadedBytes = 0;

        progress?.Report(new DownloadProgress(0, totalBytes));

        do
        {
            bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
            downloadedBytes += bytesRead;

            await destination.WriteAsync(buffer, 0, bytesRead, cancellationToken);

            progress?.Report(new DownloadProgress(downloadedBytes, totalBytes));
        }
        while (bytesRead > 0);
    }

    public Task DownloadGgmlModelAsync(GgmlType type, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, string modelVersion = "v4", QuantizationType quantizationType = QuantizationType.NoQuantization, CancellationToken cancellationToken = default)
    {
        var subDirectory = GetQuantizationSubDirectory(quantizationType);
        var modelName = GetModelName(type);
        var url = $"{modelVersion}/{subDirectory}/{modelName}.bin";

        return DownloadModelAsync(url, destination, bufferSize, progress, cancellationToken);
    }

    public Task DownloadOpenVinoModelAsync(GgmlType type, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, string modelVersion = "v4", CancellationToken cancellationToken = default)
    {
        var modelName = GetModelName(type);
        var url = $"{modelVersion}/openvino/{modelName}-encoder.zip";

        return DownloadModelAsync(url, destination, bufferSize, progress, cancellationToken);
    }

    public Task DownloadEncoderCoreMLModelAsync(GgmlType type, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, string modelVersion = "v4", CancellationToken cancellationToken = default)
    {
        var modelName = GetModelName(type);
        var url = $"{modelVersion}/coreml/{modelName}-encoder.zip";

        return DownloadModelAsync(url, destination, bufferSize, progress, cancellationToken);
    }

    public Task DownloadGgmlSileroVadModelAsync(Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, SileroVadType type = SileroVadType.V6_2_0, string modelVersion = "v4", CancellationToken cancellationToken = default)
    {
        var modelName = GetSileroVadModelName(type);
        var url = $"{modelVersion}/vad/{modelName}.bin";

        return DownloadModelAsync(url, destination, bufferSize, progress, cancellationToken);
    }
}