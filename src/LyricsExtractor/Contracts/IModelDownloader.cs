using LyricsExtractor.Entities;
using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IModelDownloader
{
    string GetModelName(GgmlType type);
    string GetQuantizationSubDirectory(QuantizationType quantizationType);
    string GetSileroVadModelName(SileroVadType type);
    string GetOpenVinoManifestFileName(GgmlType type);

    Task DownloadGgmlModelAsync(GgmlType type, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, string modelVersion = "v4", QuantizationType quantizationType = QuantizationType.NoQuantization, CancellationToken cancellationToken = default);
    Task DownloadOpenVinoModelAsync(GgmlType type, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, string modelVersion = "v4", CancellationToken cancellationToken = default);
    Task DownloadEncoderCoreMLModelAsync(GgmlType type, Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, string modelVersion = "v4", CancellationToken cancellationToken = default);
    Task DownloadGgmlSileroVadModelAsync(Stream destination, int bufferSize, IProgress<DownloadProgress>? progress = null, SileroVadType type = SileroVadType.V6_2_0, string modelVersion = "v4", CancellationToken cancellationToken = default);
}