namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record HistogramEntriesDto {
        public int Year { get; init; }
        public int Month { get; init; }
        public int QuoteCount { get; init; }
    }
}
