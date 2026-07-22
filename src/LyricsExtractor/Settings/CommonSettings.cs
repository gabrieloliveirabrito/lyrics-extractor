using System.ComponentModel;
using Spectre.Console.Cli;

namespace LyricsExtractor.Settings;

public class CommonSettings : CommandSettings
{
    [CommandOption("-v|--verbose")]
    [Description("Enable verbose mode")]
    [DefaultValue(false)]
    public bool Verbose { get; set; } = false;

    [CommandOption("-q|--quiet")]
    [Description("Enable quiet mode")]
    [DefaultValue(false)]
    public bool Quiet { get; set; } = false;

    [CommandOption("-d|--debug")]
    [Description("Enable debug mode")]
    [DefaultValue(false)]
    public bool Debug { get; set; } = false;
}