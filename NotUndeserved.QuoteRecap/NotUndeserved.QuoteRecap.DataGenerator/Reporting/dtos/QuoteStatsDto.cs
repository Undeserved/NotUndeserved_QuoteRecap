namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record QuoteStatsDto {
        public int QuoteId { get; init; }
        public string Content { get; init; } = string.Empty;
        public int Hits { get; init; }
        public int Year { get; init; }
    }
}
