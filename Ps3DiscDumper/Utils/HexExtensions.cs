using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Ps3DiscDumper.Utils;

public static class HexExtensions
{
    public static byte[] ToByteArray(this string hexString)
        => Convert.FromHexString(hexString);

    [return: NotNullIfNotNull("bytes")]
    public static string? ToHexString(this byte[]? bytes)
        => bytes?.AsSpan().ToHexString();

    public static string ToHexString(this ReadOnlySpan<byte> bytes)
        => Convert.ToHexStringLower(bytes);
}