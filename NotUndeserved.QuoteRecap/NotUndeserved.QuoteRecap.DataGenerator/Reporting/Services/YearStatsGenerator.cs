using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class YearStatsGenerator : IReportingService<YearStatsDto> {
        private readonly ISourceDataContainer sourceData;
        private static readonly DateOnly THRESHOLD_DATE = new DateOnly(2026, 1, 1);
        private static readonly DateTime THRESHOLD_DATETIME = new DateTime(2026, 1, 1);

        public YearStatsGenerator(
            ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<YearStatsDto> Generate() {
            List<Quote> currentYearQuotes = sourceData.Quotes
                .Where(quote =>
                    quote.Date >= THRESHOLD_DATE)
                .ToList();

            List<QuoteLog> currentYearQuoteLogs = sourceData.QuoteLogs
                .Where(quoteLog =>
                    quoteLog.RequestDate >= THRESHOLD_DATETIME)
                .ToList();

            Quote? mostRequestedQuote = GetMostRequestedQuote(currentYearQuoteLogs);
            (DateOnly Day, int Count) peakRequest = GetPeakRequestDay(currentYearQuoteLogs);

            YearStatsDto yearStats = new YearStatsDto {
                QuoteCount = sourceData.Quotes.Count,
                YearCount = currentYearQuotes.Count,
                GameCount = currentYearQuotes
                    .Select(quote => quote.Game)
                    .Distinct()
                    .Count(),
                RequestCount = currentYearQuoteLogs.Count,
                MostRequestedQuoteId = mostRequestedQuote?.Id ?? 0,
                MostRequestedQuoteContent = mostRequestedQuote?.Content ?? string.Empty,
                MostQuotedGame = GetMostQuotedGame(currentYearQuotes),
                MemeStat = 0,
                LongestGapInDays = GetLongestGapInDays(currentYearQuotes),
                PeakRequestDay = peakRequest.Day,
                PeakRequestCount = peakRequest.Count,
                UnrequestedQuote = GetUnrequestedQuoteCount()
            };

            return new List<YearStatsDto> { yearStats };
        }

        private Quote? GetMostRequestedQuote(IReadOnlyList<QuoteLog> quoteLogs) {
            return (
                from quote in sourceData.Quotes
                join quoteLog in quoteLogs
                    on (long)quote.Id equals quoteLog.QuoteId
                group quoteLog by quote into quoteRequests
                orderby quoteRequests.Count() descending, quoteRequests.Key.Id
                select quoteRequests.Key
            ).FirstOrDefault();
        }

        private string GetMostQuotedGame(IReadOnlyList<Quote> quotes) {
            return quotes
                .GroupBy(quote => quote.Game)
                .OrderByDescending(game => game.Count())
                .ThenBy(game => game.Key, StringComparer.Ordinal)
                .Select(game => game.Key)
                .FirstOrDefault() ?? string.Empty;
        }

        private int GetLongestGapInDays(IReadOnlyList<Quote> quotes) {
            List<DateOnly> quoteDates = quotes
                .Select(quote => quote.Date)
                .Distinct()
                .OrderBy(date => date)
                .ToList();

            int longestGap = 0;

            for (int index = 1; index < quoteDates.Count; index++) {
                int gapInDays = quoteDates[index].DayNumber - quoteDates[index - 1].DayNumber;

                if (gapInDays > longestGap) {
                    longestGap = gapInDays;
                }
            }

            return longestGap;
        }

        private (DateOnly Day, int Count) GetPeakRequestDay(
            IReadOnlyList<QuoteLog> quoteLogs) {

            IGrouping<DateOnly, QuoteLog>? peakRequestDay = quoteLogs
                .GroupBy(quoteLog => DateOnly.FromDateTime(quoteLog.RequestDate))
                .OrderByDescending(day => day.Count())
                .ThenBy(day => day.Key)
                .FirstOrDefault();

            if (peakRequestDay == null) {
                return (DateOnly.MinValue, 0);
            }

            return (peakRequestDay.Key, peakRequestDay.Count());
        }

        private int GetUnrequestedQuoteCount() {
            HashSet<long> requestedQuoteIds = sourceData.QuoteLogs
                .Select(quoteLog => quoteLog.QuoteId)
                .ToHashSet();

            return sourceData.Quotes.Count(quote =>
                !requestedQuoteIds.Contains(quote.Id));
        }
    }
}
