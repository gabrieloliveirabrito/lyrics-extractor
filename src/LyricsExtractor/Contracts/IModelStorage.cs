using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IModelStorage
{
    string GetFilePath(GgmlType model);
    bool TryGetFilePath(GgmlType model, out string filePath);
    bool Exists(GgmlType model);
    bool Delete(GgmlType model);
}