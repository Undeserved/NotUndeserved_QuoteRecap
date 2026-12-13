using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class GameStatsGenerator : IReportingService<GameStatsDto> {
        private readonly ISourceDataContainer sourceData;
        private static readonly DateOnly THRESHOLD_DATE = new DateOnly(2026, 1, 1);

        public GameStatsGenerator(ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<GameStatsDto> Generate() {
            return sourceData.Quotes
                .Where(x => x.Date >= THRESHOLD_DATE)
                .GroupBy(quote => new {
                    quote.Game,
                    quote.Date.Year
                })
                .Select(group => {
                    var quoteCount = group.Count();

                    return new GameStatsDto {
                        Game = group.Key.Game,
                        QuoteCount = quoteCount
                    };
                })
                .OrderByDescending(report => report.QuoteCount)
                .ToList();
        }
    }
}
