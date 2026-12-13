using NotUndeserved.QuoteRecap.DataGenerator.Configuration;
using System.Text.Json;

namespace NotUndeserved.QuoteRecap.DataGenerator {
    public class JsonExporter {
        private readonly string _outputPath;
        private readonly JsonSerializerOptions _serializerOptions;

        public JsonExporter(GeneratorOptions options) {
            _outputPath = options.OutputPath;

            _serializerOptions = new JsonSerializerOptions {
                WriteIndented = true
            };
        }

        public async Task ExportAsync<T>(T report, string fileName, CancellationToken cancellationToken = default) {
            string filePath = Path.Combine(_outputPath, $"{fileName}.json");

            await using FileStream stream = File.Create(filePath);

            // unnecessary tag

            await JsonSerializer.SerializeAsync(
                stream,
                report,
                _serializerOptions,
                cancellationToken);
        }
    }
}
