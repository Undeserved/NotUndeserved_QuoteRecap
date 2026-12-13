namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record TopClipsDto {
        public string Title { get; init; } = string.Empty;
        public string RawUrl { get; init; } = string.Empty;
        public int ViewCount { get; init; }
    }
}
