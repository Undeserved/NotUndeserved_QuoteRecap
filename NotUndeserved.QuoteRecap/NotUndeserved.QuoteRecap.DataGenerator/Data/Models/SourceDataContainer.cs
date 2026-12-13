namespace NotUndeserved.QuoteRecap.DataGenerator.Data.Models {
    public interface ISourceDataContainer {
        IReadOnlyList<Quote> Quotes { get; }
        IReadOnlyList<QuoteLog> QuoteLogs { get; }
        IReadOnlyList<ChatQuote> ChatQuotes { get; }
    }

    public class SourceDataContainer : ISourceDataContainer {
        public IReadOnlyList<Quote> Quotes { get; init; } = Array.Empty<Quote>();
        public IReadOnlyList<QuoteLog> QuoteLogs { get; init; } = Array.Empty<QuoteLog>();
        public IReadOnlyList<ChatQuote> ChatQuotes { get; init; } = Array.Empty<ChatQuote>();
    }
}
