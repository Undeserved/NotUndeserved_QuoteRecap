namespace NotUndeserved.QuoteRecap.DataGenerator.Data.DbModels {
    public record DbQuoteLog {
        public long LogEntry { get; init; }
        public long QuoteId { get; init; }
        public string RequestDate { get; init; } = string.Empty;
    }
}
