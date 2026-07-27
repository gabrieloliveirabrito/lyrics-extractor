using LyricsExtractor.Entities;
using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IWhisperService
{
    List<GgmlType> ListModels();
    Task ExtracyLyrics(Stream origin, Stream destination, GgmlType type, string[]? languages = null, CancellationToken cancellationToken = default);
}