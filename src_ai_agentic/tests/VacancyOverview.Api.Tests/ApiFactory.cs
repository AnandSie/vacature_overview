using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// Hosts the real application over HTTP. By default it uses a fresh, uniquely named
/// in-memory SQLite database that lives as long as this factory; pass a connection
/// string to use something else (for example a file, to simulate a restart).
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _environment;
    private readonly SqliteConnection? _keepAlive;

    public ApiFactory(string? connectionString = null, string environment = "Development")
    {
        _environment = environment;
        if (connectionString is null)
        {
            _connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared";
            // A shared in-memory database is dropped when its last connection closes.
            _keepAlive = new SqliteConnection(_connectionString);
            _keepAlive.Open();
        }
        else
        {
            _connectionString = connectionString;
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.UseSetting("ConnectionStrings:VacancyOverview", _connectionString);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _keepAlive?.Dispose();
        }
    }
}
