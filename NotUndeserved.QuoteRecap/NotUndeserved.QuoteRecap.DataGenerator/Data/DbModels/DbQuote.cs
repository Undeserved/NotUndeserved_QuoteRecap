namespace NotUndeserved.QuoteRecap.DataGenerator.Data.DbModels {
    public record DbQuote {
        public int Id { get; init; }
        public string Content { get; init; } = string.Empty;
        public string Game { get; init; } = string.Empty;
        public string Date { get; init; } = string.Empty;
    }
}
