using LyricsExtractor.Entities;
using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IWhisperService
{
    List<GgmlType> ListModels();
    Task DownloadModelAsync(GgmlType model, IProgress<DownloadProgress> progress, CancellationToken cancellationToken = default);
}