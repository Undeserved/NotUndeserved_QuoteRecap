using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class HistogramEntriesGenerator : IReportingService<HistogramEntriesDto> {
        private readonly ISourceDataContainer sourceData;

        public HistogramEntriesGenerator(ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<HistogramEntriesDto> Generate() {
            return sourceData.Quotes
                .GroupBy(quote => new {
                    quote.Date.Year,
                    quote.Date.Month
                })
                .OrderBy(group => group.Key.Year)
                .ThenBy(group => group.Key.Month)
                .Select(group => new HistogramEntriesDto {
                    Year = group.Key.Year,
                    Month = group.Key.Month,
                    QuoteCount = group.Count()
                })
                .ToList();
        }
    }
}
