using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class QuoteStatsGenerator : IReportingService<QuoteStatsDto> {
        private readonly ISourceDataContainer sourceData;
        private static readonly DateTime THRESHOLD_DATE = new DateTime(2026, 1, 1);

        public QuoteStatsGenerator(ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<QuoteStatsDto> Generate() {
            return sourceData.QuoteLogs
                .Where(quoteLog => quoteLog.RequestDate >= THRESHOLD_DATE)
                .GroupBy(quoteLog => quoteLog.QuoteId)
                .Select(group => new {
                    QuoteId = group.Key,
                    Hits = group.Count()
                })
                .Join(
                    sourceData.Quotes,
                    quoteStats => quoteStats.QuoteId,
                    quote => quote.Id,
                    (quoteStats, quote) => new QuoteStatsDto {
                        QuoteId = quote.Id,
                        Content = quote.Content,
                        Hits = quoteStats.Hits,
                        Year = THRESHOLD_DATE.Year
                    })
                .OrderByDescending(quoteStats => quoteStats.Hits)
                .Take(10)
                .ToList();
        }
    }
}