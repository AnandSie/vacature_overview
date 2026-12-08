using Microsoft.Data.Sqlite;

namespace VacatureOverview.Api.Data;

internal static class SqliteDatabase
{
    /// <summary>
    /// Resolves a relative database file against the content root (the project folder under
    /// <c>dotnet run</c>, otherwise the working directory or <c>--contentRoot</c>). In-memory databases, <c>|DataDirectory|</c> and
    /// <c>file:</c> URIs are left alone.
    /// </summary>
    public static string ResolveConnectionString(string? connectionString, string contentRoot)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString
            ?? throw new InvalidOperationException("Connection string 'Vacatures' is missing."));
        if (string.IsNullOrWhiteSpace(builder.DataSource))
        {
            // SQLite would give every connection its own throwaway database, losing the migrated schema.
            throw new InvalidOperationException("Connection string 'Vacatures' has no Data Source.");
        }

        var isFile = builder.DataSource != ":memory:"
            && builder.Mode != SqliteOpenMode.Memory
            && !builder.DataSource.StartsWith("|DataDirectory|", StringComparison.OrdinalIgnoreCase)
            && !builder.DataSource.StartsWith("file:", StringComparison.OrdinalIgnoreCase);
        if (isFile && !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(contentRoot, builder.DataSource);
        }

        return builder.ToString();
    }
}
