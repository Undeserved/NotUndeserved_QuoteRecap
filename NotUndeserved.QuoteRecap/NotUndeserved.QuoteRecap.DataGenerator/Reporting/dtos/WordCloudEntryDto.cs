namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record WordCloudEntryDto {
        public string Word { get; init; } = string.Empty;
        public int Count { get; init; }
    }
}