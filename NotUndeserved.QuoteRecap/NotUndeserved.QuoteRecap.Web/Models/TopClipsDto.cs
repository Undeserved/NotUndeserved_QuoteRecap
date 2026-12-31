namespace NotUndeserved.QuoteRecap.Web.Models {
    public record TopClipsDto {
        public string Title { get; init; } = string.Empty;
        public string RawUrl { get; init; } = string.Empty;
        public int ViewCount { get; init; }
    }
}
