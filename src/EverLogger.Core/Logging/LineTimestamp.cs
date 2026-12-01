using System;
using System.Globalization;

namespace EverLogger.Core.Logging;

/// <summary>Formats the local receive time at the start of a line.</summary>
public static class LineTimestamp
{
    private const string PrefixFormat = "HH':'mm':'ss'.'fff' '";
    internal const int PrefixLength = 13;

    public static string FormatPrefix(DateTime localTime) =>
        localTime.ToString(PrefixFormat, CultureInfo.InvariantCulture);

    internal static void WritePrefix(DateTime localTime, Span<byte> destination) =>
        localTime.TryFormat(destination, out _, PrefixFormat, CultureInfo.InvariantCulture);

    internal static bool IsPrefix(ReadOnlySpan<byte> prefix) =>
        prefix[2] == ':' && prefix[5] == ':' && prefix[8] == '.' && prefix[12] == ' ' &&
        IsTwoDigitsBelow(prefix[0], prefix[1], 24) &&
        IsTwoDigitsBelow(prefix[3], prefix[4], 60) &&
        IsTwoDigitsBelow(prefix[6], prefix[7], 60) &&
        IsDigit(prefix[9]) && IsDigit(prefix[10]) && IsDigit(prefix[11]);

    private static bool IsTwoDigitsBelow(byte first, byte second, int limit) =>
        IsDigit(first) && IsDigit(second) && (first - '0') * 10 + second - '0' < limit;

    private static bool IsDigit(byte value) => value >= '0' && value <= '9';
}
