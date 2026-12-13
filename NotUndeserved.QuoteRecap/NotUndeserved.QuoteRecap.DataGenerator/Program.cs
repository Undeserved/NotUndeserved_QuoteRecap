using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NotUndeserved.QuoteRecap.DataGenerator;
using NotUndeserved.QuoteRecap.DataGenerator.Configuration;
using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Data.Queries;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.dtos;
using NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile(
    Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
    optional: false,
    reloadOnChange: false);

builder.Services
    .AddOptions<GeneratorOptions>()
    .Bind(builder.Configuration.GetSection(GeneratorOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.DatabasePath),
        "DatabasePath must be configured, you donut.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.OutputPath),
        "OutputPath must be configured, you oaf.")
    .Validate(
        options => options.DateThreshold != DateTime.MinValue,
        "DateThreshold must be expressed in a valid date format, you dolt.")
    .ValidateOnStart();

using var host = builder.Build();
var generatorOptions = host.Services.GetRequiredService<IOptions<GeneratorOptions>>();

SqliteSourceReader reader = new SqliteSourceReader(generatorOptions);

Console.WriteLine("Quote Recap 2026 - Data Generator");
Console.WriteLine("---------------------------------");
Console.WriteLine($"Source database: {generatorOptions.Value.DatabasePath}");
Console.WriteLine();

SourceDataContainer sourceData = await reader.ReadAsync();

Console.WriteLine("Extraction completed successfully.");
Console.WriteLine();
Console.WriteLine($"Streamer quotes: {sourceData.Quotes.Count:N0}");
Console.WriteLine($"Quote requests:  {sourceData.QuoteLogs.Count:N0}");
Console.WriteLine($"Chat quotes:     {sourceData.ChatQuotes.Count:N0}");


//reports

GameStatsGenerator gameStatsGenerator = new GameStatsGenerator(sourceData);
HistogramEntriesGenerator histogramEntriesGenerator = new HistogramEntriesGenerator(sourceData);
HourSummaryGenerator hourSummaryGenerator = new HourSummaryGenerator(sourceData);
QuoteStatsGenerator quoteStatsGenerator = new QuoteStatsGenerator(sourceData);
WordCloudEntriesGenerator wordCloudEntriesGenerator = new WordCloudEntriesGenerator(sourceData);
YearStatsGenerator yearStatsGenerator = new YearStatsGenerator(sourceData);

// Generate reports
IReadOnlyList<GameStatsDto> gameStats = gameStatsGenerator.Generate();
IReadOnlyList<HistogramEntriesDto> histogramEntries = histogramEntriesGenerator.Generate();
IReadOnlyList<HourSummaryDto> hourSummary = hourSummaryGenerator.Generate();
IReadOnlyList<QuoteStatsDto> quoteStats = quoteStatsGenerator.Generate();
IReadOnlyList<WordCloudEntryDto> wordCloudEntries = wordCloudEntriesGenerator.Generate();
IReadOnlyList<YearStatsDto> yearStats = yearStatsGenerator.Generate();

// Export reports
JsonExporter exporter = new JsonExporter(generatorOptions.Value);

await exporter.ExportAsync(gameStats, "gameStats");
await exporter.ExportAsync(histogramEntries, "histogramEntries");
await exporter.ExportAsync(hourSummary, "hourSummary");
await exporter.ExportAsync(quoteStats, "quoteStats");
await exporter.ExportAsync(wordCloudEntries, "wordCloudEntries");
await exporter.ExportAsync(yearStats, "yearStats");

Console.WriteLine();
Console.WriteLine("Report generation and export completed successfully.");