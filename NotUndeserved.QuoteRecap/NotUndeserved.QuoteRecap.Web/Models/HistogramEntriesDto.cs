namespace NotUndeserved.QuoteRecap.Web.Models {
    public record HistogramEntriesDto {
        public int Year { get; init; }
        public int Month { get; init; }
        public int QuoteCount { get; init; }
    }
}
