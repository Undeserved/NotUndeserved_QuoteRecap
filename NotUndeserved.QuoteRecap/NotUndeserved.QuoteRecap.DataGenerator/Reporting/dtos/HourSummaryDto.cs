namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos {
    public record HourSummaryDto {
        public int Weekday { get; init; }
        public int Hour { get; init; }
        public int Count { get; init; }
    }
}
