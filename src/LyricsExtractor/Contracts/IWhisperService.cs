using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IWhisperService
{
    string GetModelPath(GgmlType ggml);
    List<GgmlType> ListModels();
    Task DownloadModelAsync(string modelName, CancellationToken cancellationToken = default);
}