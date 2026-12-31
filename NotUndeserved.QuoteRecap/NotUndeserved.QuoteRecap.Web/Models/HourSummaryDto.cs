namespace NotUndeserved.QuoteRecap.Web.Models {
    public record HourSummaryDto {
        public int Weekday { get; init; }
        public int Hour { get; init; }
        public int Count { get; init; }
    }
}
