namespace NotUndeserved.QuoteRecap.DataGenerator.Configuration {
    public class GeneratorOptions {
        public const string SectionName = "Generator";
        public string DatabasePath { get; set; } = string.Empty;
        public string OutputPath { get; set; } = string.Empty;
        public DateTime DateThreshold { get; set; }
    }
}

