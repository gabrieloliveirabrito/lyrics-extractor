using Spectre.Console.Cli;

namespace LyricsExtractor.Interceptors;

public class SettingsInterceptor : ICommandInterceptor
{
    public void Intercept(CommandContext context, CommandSettings settings)
    {
        
    }

    public void InterceptResult(CommandContext context, CommandSettings settings, ref int result)
    {
        
    }
}