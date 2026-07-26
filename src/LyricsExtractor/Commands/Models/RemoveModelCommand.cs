using System.ComponentModel;
using LyricsExtractor.Contracts;
using LyricsExtractor.Entities;
using LyricsExtractor.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using Whisper.net.Ggml;

namespace LyricsExtractor.Commands.Models;

[Description("Remove a installed Whisper model from application data")]
public class RemoveModelCommand(IModelStorage modelStorage, IWhisperService whisperService) : Command<RemoveModelCommand.Settings>
{
    public class Settings : CommonSettings
    {
        [CommandOption("-m|--model-name <name>", isRequired: false)]
        [Description("The Whisper model name (see model list to get all names)")]
        public GgmlType? Model { get; set; }

        [CommandOption("-a|--all", isRequired: false)]
        [Description("Clear all whisper model files")]
        [DefaultValue(false)]
        public bool All { get; set; } = false;
    }

    protected override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        if (settings.All)
        {
            var models = whisperService.ListModels();

            foreach (var model in models)
            {
                if (!modelStorage.Exists(model))
                {
                    continue;
                }

                if (DeleteModel(model) != 0)
                {
                    return 1;
                }
            }

            return 0;
        }
        else
        {
            return DeleteModel(settings.Model ?? throw new NullReferenceException($"The model parameter is not informed!"));
        }
    }

    private int DeleteModel(GgmlType model)
    {
        if (modelStorage.Delete(model))
        {
            return 0;
        }
        else
        {
            return 1;
        }
    }
}