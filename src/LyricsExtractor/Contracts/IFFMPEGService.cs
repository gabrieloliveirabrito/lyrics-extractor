namespace LyricsExtractor.Contracts;

public interface IFFMPEGService
{
    string GetLibraryPath();
    Task<string> ExtractWAVAsync(string inputPath, string? outputPath = null, string codec = "pcm_s16le", int channels = 1, int sampleRate = 16000);
}