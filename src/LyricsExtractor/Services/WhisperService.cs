using System.Diagnostics;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Whisper.net;
using Whisper.net.Ggml;

namespace LyricsExtractor.Services;

public class WhisperService : IWhisperService
{
    public List<GgmlType> ListModels()
    {
        return Enum.GetValues<GgmlType>().ToList();
    }
}