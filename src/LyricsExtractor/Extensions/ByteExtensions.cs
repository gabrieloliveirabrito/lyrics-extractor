using System.Globalization;

namespace LyricsExtractor.Extensions;

public static class ByteExtensions
{
    private static readonly string[] Units =
    [
        "B", "KB", "MB", "GB", "TB", "PB", "EB"
    ];

    public static string ToReadableSize(this long bytes, int decimals = 2)
    {
        if (bytes < 0)
            throw new ArgumentOutOfRangeException(nameof(bytes));

        if (bytes == 0)
            return "0 B";

        double size = bytes;
        int unit = 0;

        while (size >= 1024 && unit < Units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        var calculatedSize = Math.Round(size, decimals).ToString($"F{decimals}", CultureInfo.InvariantCulture);
        return $"{calculatedSize} {Units[unit]}";
    }

    public static string ToReadableSize(this int bytes, int decimals = 2)
        => ((long)bytes).ToReadableSize(decimals);
}