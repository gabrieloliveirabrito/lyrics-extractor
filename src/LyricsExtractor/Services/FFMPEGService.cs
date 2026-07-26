using System.Diagnostics;
using LyricsExtractor.Commands;
using LyricsExtractor.Contracts;
using LyricsExtractor.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LyricsExtractor.Services;

public class FFMPEGService(ILogger<FFMPEGService> logger, ExtractSettings? extractSettings) : IFFMPEGService
{
    private string? GetUnixFFMPEGPath()
    {
        var psi = new ProcessStartInfo
        {
            FileName = "which",
            Arguments = "ffmpeg",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(psi);
        process?.WaitForExit();

        if (process?.ExitCode == 0)
        {
            return process.StandardOutput.ReadToEnd().Trim();
        }

        return null;
    }

    private string? GetWindowsFFMPEGPath()
    {
        if (!string.IsNullOrEmpty(extractSettings?.FFmpegPath))
        {
            return extractSettings.FFmpegPath;
        }
        const string executableName = "ffmpeg.exe";

        string localPath = Path.Combine(AppContext.BaseDirectory, executableName);
        if (File.Exists(localPath))
        {
            return localPath;
        }

        var pathEnvironment = Environment.GetEnvironmentVariable("PATH");
        if (!string.IsNullOrEmpty(pathEnvironment))
        {
            var pathDirectories = pathEnvironment.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var pathDirectory in pathDirectories)
            {
                var fullPath = Path.Combine(pathDirectory, executableName).Trim('"');
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }
        }

        return null;
    }

    public string GetLibraryPath()
    {
        string? path;
        if (!string.IsNullOrEmpty(extractSettings?.FFmpegPath))
        {
            path = extractSettings.FFmpegPath;
        }
        else
        {
            if (OperatingSystem.IsWindows())
            {
                path = GetWindowsFFMPEGPath();
            }
            else
            {
                path = GetUnixFFMPEGPath();
            }
        }

        if (string.IsNullOrEmpty(path))
        {
            throw new InvalidOperationException("FFMPEG path not found");
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"FFMPEG path {path} not found");
        }

        return path ?? throw new InvalidOperationException("FFMPEG path not found");
    }

    public Task<string> ExtractWAVAsync(string inputPath, string? outputPath = null, string codec = "pcm_s16le", int channels = 1, int sampleRate = 16000)
    {
        var ffmpegPath = GetLibraryPath();
        if (!File.Exists(inputPath))
        {
            throw new FileNotFoundException($"Input file {inputPath} not found");
        }

        if (string.IsNullOrEmpty(outputPath))
        {
            outputPath = $"{Path.GetTempFileName()}.wav";
        }

        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        var psi = new ProcessStartInfo
        {
            FileName = ffmpegPath,
            Arguments = $"-i {inputPath} -hide_banner -loglevel error -stats -vn -acodec {codec} -ar {sampleRate} -ac {channels} {outputPath}",
            RedirectStandardOutput = true,
            RedirectStandardError = false,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = new Process();
        process.StartInfo = psi;
        process.OutputDataReceived += (sender, e) =>
        {
            logger.LogInformation(e.Data);
        };

        if (!process.Start())
        {
            throw new InvalidOperationException($"Failed to start FFMPEG process");
        }

        logger.LogInformation($"Extracting WAV from {inputPath} to {outputPath}");
        process.BeginOutputReadLine();
        process.WaitForExit();

        return Task.FromResult(outputPath);
    }
}