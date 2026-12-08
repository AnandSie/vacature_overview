using VacatureOverview.Api.Data;

namespace VacatureOverview.Api.Tests;

public class SqliteDatabaseTests
{
    private static readonly string ContentRoot = Path.Combine(Path.GetTempPath(), "app");

    [Fact]
    public void Relative_file_is_resolved_against_the_content_root()
    {
        var result = SqliteDatabase.ResolveConnectionString("Data Source=vacatures.db", ContentRoot);

        Assert.Equal($"Data Source={Path.Combine(ContentRoot, "vacatures.db")}", result);
    }

    [Fact]
    public void Absolute_file_is_kept()
    {
        var path = Path.Combine(Path.GetTempPath(), "elsewhere.db");

        var result = SqliteDatabase.ResolveConnectionString($"Data Source={path}", ContentRoot);

        Assert.Equal($"Data Source={path}", result);
    }

    [Theory]
    [InlineData("Data Source=:memory:")]
    [InlineData("Data Source=shared;Mode=Memory")]
    [InlineData("Data Source=|DataDirectory|vacatures.db")]
    [InlineData("Data Source=file:vacatures.db?cache=shared")]
    public void Special_data_sources_are_kept(string connectionString)
    {
        var result = SqliteDatabase.ResolveConnectionString(connectionString, ContentRoot);

        Assert.DoesNotContain(ContentRoot, result);
    }

    [Fact]
    public void Missing_connection_string_fails_clearly()
    {
        var error = Assert.Throws<InvalidOperationException>(() => SqliteDatabase.ResolveConnectionString(null, ContentRoot));

        Assert.Contains("Vacatures", error.Message);
    }

    [Theory]
    [InlineData("Data Source=")]
    [InlineData("Mode=ReadWriteCreate")]
    public void Empty_data_source_fails_clearly(string connectionString)
    {
        var error = Assert.Throws<InvalidOperationException>(() => SqliteDatabase.ResolveConnectionString(connectionString, ContentRoot));

        Assert.Contains("Data Source", error.Message);
    }
}
