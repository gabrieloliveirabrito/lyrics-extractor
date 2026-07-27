using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using Microsoft.Extensions.Logging;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Spectre.Console;
using Whisper.net;
using Whisper.net.Ggml;

namespace LyricsExtractor.Services;

public class WhisperService(IModelStorage modelStorage) : IWhisperService
{
    public List<GgmlType> ListModels()
    {
        return Enum.GetValues<GgmlType>().ToList();
    }

    public async Task ExtracyLyrics(Stream origin, Stream destination, GgmlType type, string[]? languages = null, CancellationToken cancellationToken = default)
    {
        var modelPath = modelStorage.GetFilePath(type);

        using var factory = WhisperFactory.FromPath(modelPath);
        var builder = factory.CreateBuilder().WithPrintProgress().WithPrintResults().WithTokenTimestamps().SplitOnWord();

        if (languages?.Length is > 0)
        {
            foreach (var language in languages)
            {
                Console.WriteLine(language);
                builder.WithLanguage(language);
            }
        }
        else
        {
            builder.WithLanguageDetection();
        }

        using var wavStream = new MemoryStream();
        using var reader = new WaveFileReader(origin);
        
        var sampleProvider = reader.ToSampleProvider();
        var resampler = new WdlResamplingSampleProvider(sampleProvider, 16000);
        var waveProvider = resampler.ToWaveProvider16();

        WaveFileWriter.WriteWavFileToStream(wavStream, waveProvider);
        wavStream.Seek(0, SeekOrigin.Begin);

        using var streamWriter = new StreamWriter(destination, encoding: Encoding.UTF8, leaveOpen: true);
        using var processor = builder.Build();

        await foreach (var segment in processor.ProcessAsync(wavStream, cancellationToken))
        {
            await streamWriter.WriteLineAsync($"[{segment.Start:mm\\:ss\\.ff}] {segment.Text}".AsMemory(), cancellationToken);
        }
    }
}