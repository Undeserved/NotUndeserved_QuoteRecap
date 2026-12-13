using System.Globalization;

namespace NotUndeserved.QuoteRecap.DataGenerator.Utilities;

public static class DateTimeParser {
    private static readonly string[] UtcDateFormats =
    [
        "yyyy-MM-dd HH:mm:ss.FFFFFFF",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd"
    ];

    public static DateTime ParseUtc(string value) {
        var parsed = DateTime.ParseExact(
            value,
            UtcDateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);

        return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
    }

    public static DateOnly ParseDateOnly(string value) {
        var parsed = DateTime.ParseExact(
            value,
            UtcDateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);
        return DateOnly.FromDateTime(DateTime.SpecifyKind(parsed, DateTimeKind.Utc));
    }
}
