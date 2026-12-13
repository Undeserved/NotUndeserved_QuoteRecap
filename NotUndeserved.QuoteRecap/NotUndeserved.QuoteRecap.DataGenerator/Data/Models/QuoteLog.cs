namespace NotUndeserved.QuoteRecap.DataGenerator.Data.Models {
    public record QuoteLog {
        public long LogEntry { get; init; }
        public long QuoteId { get; init; }
        public DateTime RequestDate { get; init; }
    }
}
