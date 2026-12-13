
using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using NotUndeserved.QuoteRecap.DataGenerator.Configuration;
using NotUndeserved.QuoteRecap.DataGenerator.Data.DbModels;
using NotUndeserved.QuoteRecap.DataGenerator.Data.Models;
using NotUndeserved.QuoteRecap.DataGenerator.Utilities;

namespace NotUndeserved.QuoteRecap.DataGenerator.Data.Queries;

public class SqliteSourceReader {
    private readonly string _connectionString;

    public SqliteSourceReader(IOptions<GeneratorOptions> config) {
        if (!File.Exists(config.Value.DatabasePath)) {
            throw new FileNotFoundException(
                "The source SQLite database could not be found.",
                config.Value.DatabasePath);
        }

        var connectionBuilder = new SqliteConnectionStringBuilder {
            DataSource = config.Value.DatabasePath,
            Mode = SqliteOpenMode.ReadOnly
        };

        _connectionString = connectionBuilder.ToString();
    }

    public async Task<SourceDataContainer> ReadAsync(CancellationToken cancellationToken = default) {
        await using SqliteConnection connection = new SqliteConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        const string quotesSql = """
            SELECT
                "Id",
                "Content",
                "Game",
                "Date"
            FROM "Quotes"
            ORDER BY "Id";
            """;

        const string quoteLogsSql = """
            SELECT
                "LogEntry",
                "QuoteId",
                "RequestDate"
            FROM "QuoteLogs"
            ORDER BY "LogEntry";
            """;

        const string chatQuotesSql = """
            SELECT
                "QuoteId",
                "Author",
                "Game",
                "QuoteDate",
                "QuoteContent"
            FROM "ChatQuotes"
            ORDER BY "QuoteId";
            """;

        var rawQuotes = (await connection.QueryAsync<DbQuote>(
            new CommandDefinition(
                quotesSql,
                cancellationToken: cancellationToken))).AsList();

        var rawQuoteLogs = (await connection.QueryAsync<DbQuoteLog>(
            new CommandDefinition(
                quoteLogsSql,
                cancellationToken: cancellationToken))).AsList();

        var rawChatQuotes = (await connection.QueryAsync<DbChatQuote>(
            new CommandDefinition(
                chatQuotesSql,
                cancellationToken: cancellationToken))).AsList();

        var quotes = rawQuotes.Select(quote => new Quote {
            Id = quote.Id,
            Content = quote.Content,
            Game = quote.Game,
            Date = DateTimeParser.ParseDateOnly(quote.Date)
        }).ToList();

        var quoteLogs = rawQuoteLogs.Select(log => new QuoteLog {
            LogEntry = log.LogEntry,
            QuoteId = log.QuoteId,
            RequestDate = DateTimeParser.ParseUtc(log.RequestDate)
        }).ToList();

        var chatQuotes = rawChatQuotes.Select(quote => new ChatQuote {
            QuoteId = quote.QuoteId,
            Author = quote.Author,
            Game = quote.Game,
            QuoteDate = DateTimeParser.ParseDateOnly(quote.QuoteDate),
            QuoteContent = quote.QuoteContent
        }).ToList();

        return new SourceDataContainer {
            Quotes = quotes,
            QuoteLogs = quoteLogs,
            ChatQuotes = chatQuotes
        };
    }
}
