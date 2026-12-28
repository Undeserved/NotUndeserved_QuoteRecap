namespace NotUndeserved.QuoteRecap.Web.Models {
    public record WordCloudEntryDto {
        public string Word { get; init; } = string.Empty;
        public int Count { get; init; }
    }
}
