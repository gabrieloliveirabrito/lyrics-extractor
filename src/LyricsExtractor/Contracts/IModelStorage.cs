using Whisper.net.Ggml;

namespace LyricsExtractor.Contracts;

public interface IModelStorage
{
    string GetFilePath(GgmlType type);
    bool TryGetFilePath(GgmlType type, out string filePath);

    bool Exists(GgmlType type);
    bool Delete(GgmlType type);
    
    FileStream CreateTemporary(GgmlType type, bool force);
    void Commit(GgmlType type);
}