using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VacancyOverview.Infrastructure.Persistence;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// A SQLite file database that is migrated step by step, for testing a migration that changes data:
/// migrate to the migration before it, seed rows with SQL, migrate to the latest, then query the result.
/// </summary>
internal sealed class MigrationDatabase : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"vacancy-overview-migration-{Guid.NewGuid():N}.db");

    private string ConnectionString => $"Data Source={_path}";

    /// <summary>Applies every migration up to and including <paramref name="migration"/>, such as <c>"LinkVacanciesToCompanies"</c>.</summary>
    public void MigrateTo(string migration)
    {
        using var context = CreateContext();
        context.GetService<IMigrator>().Migrate(migration);
    }

    public void MigrateToLatest()
    {
        using var context = CreateContext();
        context.Database.Migrate();
    }

    public void Execute(string sql)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public object? Scalar(string sql)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var path in new[] { _path, $"{_path}-shm", $"{_path}-wal" })
        {
            File.Delete(path);
        }
    }

    private VacancyOverviewDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<VacancyOverviewDbContext>().UseSqlite(ConnectionString).Options);
}
