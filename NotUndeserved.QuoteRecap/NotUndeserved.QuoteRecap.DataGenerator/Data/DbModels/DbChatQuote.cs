namespace NotUndeserved.QuoteRecap.DataGenerator.Data.DbModels {
    public sealed record DbChatQuote {
        public long QuoteId { get; init; }
        public string Author { get; init; } = string.Empty;
        public string Game { get; init; } = string.Empty;
        public string QuoteDate { get; init; } = string.Empty;
        public string QuoteContent { get; init; } = string.Empty;
    }
}
