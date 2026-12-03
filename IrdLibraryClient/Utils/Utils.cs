using System.Diagnostics.CodeAnalysis;

namespace IrdLibraryClient.Utils;

public static class Utils
{
    public static string Trim(this string str, int maxLength)
    {
        const int minSaneLimit = 4;

        if (maxLength < minSaneLimit)
            throw new ArgumentException("Argument cannot be less than " + minSaneLimit, nameof(maxLength));

        if (string.IsNullOrEmpty(str))
            return str;

        if (str.Length > maxLength)
            return str[..(maxLength - 3)] + "...";

        return str;
    }

    public static string Truncate(this string str, int maxLength)
    {
        if (maxLength < 1)
            throw new ArgumentException("Argument must be positive, but was " + maxLength, nameof(maxLength));

        if (string.IsNullOrEmpty(str) || str.Length <= maxLength)
            return str;

        return str[..maxLength];
    }

    [return: NotNullIfNotNull(nameof(str))]
    public static string? Sanitize(this string? str)
        => str?.Replace("`", "`\u200d").Replace("@", "@\u200d");

    [return: NotNullIfNotNull(nameof(filename))]
    public static string? SanitizeFilename(this string? filename)
    {
        if (filename is not {Length: >0})
            return filename;

        filename = Path.GetFileName(filename);
        var invalidChars = Path.GetInvalidFileNameChars();
        var result = new StringBuilder(filename.Length);
        foreach (var c in filename)
            result.Append(invalidChars.Contains(c) ? '_' : c);
        return result.ToString();
    }

    public static int Clamp(this int amount, int low, int high)
        => Math.Min(high, Math.Max(amount, low));

    public static string FixDiscFsPath(this string path)
        => path.Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
}