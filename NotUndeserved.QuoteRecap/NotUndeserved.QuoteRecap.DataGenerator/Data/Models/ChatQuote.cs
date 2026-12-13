namespace NotUndeserved.QuoteRecap.DataGenerator.Data.Models {
    public sealed record ChatQuote {
        public long QuoteId { get; init; }
        public string Author { get; init; } = string.Empty;
        public string Game { get; init; } = string.Empty;
        public DateOnly QuoteDate { get; init; }
        public string QuoteContent { get; init; } = string.Empty;
    }
}
