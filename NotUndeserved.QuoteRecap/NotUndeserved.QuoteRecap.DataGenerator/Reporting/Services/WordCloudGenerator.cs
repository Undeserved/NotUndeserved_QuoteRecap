using System.Text.RegularExpressions;
using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;

namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public class WordCloudEntriesGenerator : IReportingService<WordCloudEntryDto> {
        private readonly ISourceDataContainer sourceData;
        private static readonly DateOnly THRESHOLD_DATE = new DateOnly(2026, 1, 1);

        private const int MINIMUM_WORD_COUNT = 3;
        private static readonly Regex WORD_PATTERN = new Regex(
            @"[\p{L}\p{M}\p{N}]+(?:['’][\p{L}\p{M}\p{N}]+)*",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly HashSet<string> STOP_WORDS = new HashSet<string>(
            new[] {
                "a", "able", "about", "across", "after", "all", "almost", "also",
                "am", "among", "an", "and", "any", "are", "as", "at", "be",
                "because", "been", "but", "by", "can", "cannot", "could", "did",
                "do", "does", "either", "else", "ever", "every", "for", "from",
                "get", "got", "had", "has", "have", "he", "her", "hers", "him",
                "his", "how", "however", "i", "if", "in", "into", "is", "it",
                "its", "just", "least", "let", "like", "likely", "may", "me",
                "might", "most", "must", "my", "neither", "no", "nor", "not",
                "of", "off", "often", "on", "only", "or", "other", "our",
                "own", "rather", "said", "say", "says", "she", "should",
                "since", "so", "some", "than", "that", "the", "their", "them",
                "then", "there", "these", "they", "this", "tis", "to", "too",
                "twas", "us", "wants", "was", "we", "were", "what", "when",
                "where", "which", "while", "who", "whom", "why", "will",
                "with", "would", "yet", "you", "your", "i'm", "don't",
                "it's", "he's", "that's", "i'll", "she's", "we're", 
                "they're", "you're", "i've", "you've", "we've",
            },
            StringComparer.Ordinal);

        public WordCloudEntriesGenerator(ISourceDataContainer sourceData) {
            this.sourceData = sourceData;
        }

        public IReadOnlyList<WordCloudEntryDto> Generate() {
            return sourceData.Quotes
                .Where(quote => quote.Date >= THRESHOLD_DATE)
                .SelectMany(quote => WORD_PATTERN.Matches(quote.Content)
                    .Cast<Match>()
                    .Select(match => match.Value.ToLowerInvariant()))
                .Where(word => !STOP_WORDS.Contains(word))
                .GroupBy(word => word)
                .Where(group => group.Count() > MINIMUM_WORD_COUNT)
                .Select(group => new WordCloudEntryDto {
                    Word = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(entry => entry.Count)
                .ThenBy(entry => entry.Word)
                .ToList();
        }
    }
}
