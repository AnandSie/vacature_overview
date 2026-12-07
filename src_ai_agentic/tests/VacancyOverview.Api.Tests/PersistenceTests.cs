using System.Net;
using System.Net.Http.Json;
using Microsoft.Data.Sqlite;

namespace VacancyOverview.Api.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"vacancy-overview-{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var path in new[] { _databasePath, $"{_databasePath}-shm", $"{_databasePath}-wal" })
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task A_created_company_is_still_retrievable_after_the_application_restarts()
    {
        var connectionString = $"Data Source={_databasePath}";
        Uri location;

        using (var firstRun = new ApiFactory(connectionString))
        {
            var created = await firstRun.CreateClient().PostAsJsonAsync("/companies", new
            {
                name = "Acme",
                address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
            });
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            location = created.Headers.Location!;
        }

        using var secondRun = new ApiFactory(connectionString);
        var response = await secondRun.CreateClient().GetAsync(location.PathAndQuery);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
