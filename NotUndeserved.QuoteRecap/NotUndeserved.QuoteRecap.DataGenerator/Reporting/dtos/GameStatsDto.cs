namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record GameStatsDto {
        public string Game { get; init; } = string.Empty;
        public int QuoteCount { get; init; }
    }
}
