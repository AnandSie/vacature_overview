using Microsoft.Data.Sqlite;

namespace VacatureOverview.Api.Data;

internal static class SqliteDatabase
{
    /// <summary>
    /// Resolves a relative database file against the content root, so the same database is used
    /// whichever directory the app is started from.
    /// </summary>
    public static string ResolveConnectionString(string? connectionString, string contentRoot)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString
            ?? throw new InvalidOperationException("Connection string 'Vacatures' is missing."));
        var isFile = !string.IsNullOrEmpty(builder.DataSource)
            && builder.DataSource != ":memory:"
            && builder.Mode != SqliteOpenMode.Memory;
        if (isFile && !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(contentRoot, builder.DataSource);
        }

        return builder.ToString();
    }
}
