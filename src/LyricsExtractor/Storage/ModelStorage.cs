using LyricsExtractor.Contracts;
using Microsoft.Extensions.Logging;
using Whisper.net.Ggml;

namespace LyricsExtractor.Storage;

public class ModelStorage(ILogger<ModelStorage> logger) : IModelStorage
{
    public string GetFilePath(GgmlType model)
    {
        var fileName = $"{model}.ggml";
        var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LyricsExtractor", "Models", fileName);

        return filePath;
    }

    public bool TryGetFilePath(GgmlType model, out string filePath)
    {
        filePath = GetFilePath(model);

        return Exists(model);
    }

    public bool Exists(GgmlType model)
    {
        var filePath = GetFilePath(model);

        return File.Exists(filePath);
    }

    public bool Delete(GgmlType model)
    {
        if (TryGetFilePath(model, out var filePath))
        {
            File.Delete(filePath);

            return true;
        }

        logger.LogWarning($"The model {model} not exists!");
        return false;
    }
}