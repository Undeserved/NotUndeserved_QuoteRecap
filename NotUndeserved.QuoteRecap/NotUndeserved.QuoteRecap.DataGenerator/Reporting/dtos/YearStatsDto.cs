namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record YearStatsDto {
        public int QuoteCount { get; init; }
        public int YearCount { get; init; }
        public int GameCount { get; init; }
        public int RequestCount { get; init; }
        public int MostRequestedQuoteId { get; init; }
        public string MostRequestedQuoteContent { get; init; } = string.Empty;
        public string MostQuotedGame { get; init; } = string.Empty;
        public int MemeStat { get; init; }
        public int LongestGapInDays { get; init; }
        public DateOnly PeakRequestDay { get; init; } = DateOnly.MinValue;
        public int PeakRequestCount { get; init; }
        public int UnrequestedQuote { get; init; }
    }
}
