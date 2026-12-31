namespace NotUndeserved.QuoteRecap.Web.Models {
    public record ChatQuoteDto {
        public int QuoteId { get; init; }
        public string Content { get; init; } = string.Empty;
        public string Author { get; init; } = string.Empty;
        public string Game { get; init; } = string.Empty;
    }
}
