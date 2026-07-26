using LyricsExtractor.Entities;
using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IWhisperService
{
    List<GgmlType> ListModels();
}