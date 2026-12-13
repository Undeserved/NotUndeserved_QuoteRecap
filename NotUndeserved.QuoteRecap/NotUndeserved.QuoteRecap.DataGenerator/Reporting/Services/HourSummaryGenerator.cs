using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class HourSummaryGenerator : IReportingService<HourSummaryDto> {
        private readonly ISourceDataContainer sourceData;
        private static readonly DateTime THRESHOLD_DATE = new DateTime(2026, 1, 1);

        public HourSummaryGenerator(ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<HourSummaryDto> Generate() {
            return sourceData.QuoteLogs
                .Where(quoteLog => quoteLog.RequestDate >= THRESHOLD_DATE)
                .GroupBy(quoteLog => new {
                    Weekday = quoteLog.RequestDate.DayOfWeek,
                    Hour = quoteLog.RequestDate.Hour
                })
                .OrderBy(entry => entry.Key.Weekday)
                .ThenBy(entry => entry.Key.Hour)
                .Select(entry => new HourSummaryDto {
                    Weekday = (int)entry.Key.Weekday,
                    Hour = entry.Key.Hour,
                    Count = entry.Count()
                })
                .ToList();
        }
    }
}
