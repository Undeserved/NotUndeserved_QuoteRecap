using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class HourSummaryGenerator : IReportingService<HourSummaryDto> {
        private readonly ISourceDataContainer sourceData;
        private static readonly DateTime THRESHOLD_DATE = new DateTime(2026, 1, 1);
        private static readonly TimeZoneInfo EasternTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

        public HourSummaryGenerator(ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<HourSummaryDto> Generate() {
            return sourceData.QuoteLogs
                .Where((QuoteLog quoteLog) => quoteLog.RequestDate >= THRESHOLD_DATE)
                .Select((QuoteLog quoteLog) => {
                    DateTime utcDate = DateTime.SpecifyKind(quoteLog.RequestDate, DateTimeKind.Utc);
                    DateTime easternDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, EasternTimeZone);
                    return easternDate;
                })
                .GroupBy((DateTime easternDate) => new WeekdayHourKey {
                    Weekday = easternDate.DayOfWeek,
                    Hour = easternDate.Hour
                })
                .OrderBy((IGrouping<WeekdayHourKey, DateTime> entry) => entry.Key.Weekday)
                .ThenBy((IGrouping<WeekdayHourKey, DateTime> entry) => entry.Key.Hour)
                .Select((IGrouping<WeekdayHourKey, DateTime> entry) => new HourSummaryDto {
                    Weekday = (int)entry.Key.Weekday,
                    Hour = entry.Key.Hour,
                    Count = entry.Count()
                })
                .ToList();
        }

        private sealed class WeekdayHourKey {
            public DayOfWeek Weekday { get; init; }
            public int Hour { get; init; }
        }
    }
}
