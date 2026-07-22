using System.ComponentModel;
using Spectre.Console.Cli;

namespace LyricsExtractor.Settings;

public class ExtractSettings : CommonSettings
{

    [CommandOption("-i|--input-path <path>", isRequired: true)]
    [Description("The path to the input file")]
    public string InputPath { get; set; } = string.Empty;

    [CommandOption("-o|--output-path <path>", isRequired: false)]
    [Description("The path to the output file")]
    public string? OutputPath { get; set; }

    [CommandOption("--ff|--ffmpeg-path <path>", isRequired: false)]
    [Description("The path to the ffmpeg executable")]
    public string? FFmpegPath { get; set; }

    [CommandOption("--sample-rate <rate>", isRequired: false)]
    [Description("The sample rate to use for the output file")]
    [DefaultValue(16000)]
    public int SampleRate { get; set; } = 16000;

    [CommandOption("-c|--codec <codec>", isRequired: false)]
    [Description("The codec to use for the output file")]
    [DefaultValue("pcm_s16le")]
    public string Codec { get; set; } = "pcm_s16le";

    [CommandOption("--channels <channels>", isRequired: false)]
    [Description("The number of channels to use for the output file")]
    [DefaultValue(1)]
    public int Channels { get; set; } = 1;
}