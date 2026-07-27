using LyricsExtractor.Contracts;
using Microsoft.Extensions.Logging;
using Whisper.net.Ggml;

namespace LyricsExtractor.Storage;

public class ModelStorage(ILogger<ModelStorage> logger) : IModelStorage
{
    public const string ModelExtension = "ggml";
    public const string TemporaryExtension = "temp";

    private static string GetBaseDirectory()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LyricsExtractor", "Models");
    }

    public string GetFilePath(GgmlType model)
    {
        var fileName = $"{model}.{ModelExtension}";
        var baseDirectory = GetBaseDirectory();

        var filePath = Path.Combine(baseDirectory, fileName);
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

    public FileStream CreateTemporary(GgmlType type, bool force)
    {
        if (TryGetFilePath(type, out var filePath))
        {
            if (force)
            {
                File.Delete(filePath);
            }
            else
            {
                throw new InvalidOperationException($"The model file {filePath} already exists!");
            }
        }

        var directoryPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        filePath = Path.ChangeExtension(filePath, TemporaryExtension);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return File.Create(filePath);
    }

    public void Commit(GgmlType type)
    {
        if (TryGetFilePath(type, out var filePath))
        {
            throw new InvalidOperationException($"The model file {filePath} already exists!");
        }

        var tempFilePath = Path.ChangeExtension(filePath, TemporaryExtension);
        File.Move(tempFilePath, filePath);
    }
}