namespace NotUndeserved.QuoteRecap.DataGenerator.Data.Models {
    public record Quote {
        public int Id { get; init; }
        public string Content { get; init; } = string.Empty;
        public string Game { get; init; } = string.Empty;
        public DateOnly Date { get; init; }
    }
}
