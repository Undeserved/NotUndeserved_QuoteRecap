namespace NotUndeserved.QuoteRecap.Web.Models {
    public record GameStatsDto {
        public string Game { get; init; } = string.Empty;
        public int QuoteCount { get; init; }
    }
}
