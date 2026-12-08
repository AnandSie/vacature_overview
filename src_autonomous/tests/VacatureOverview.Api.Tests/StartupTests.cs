using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VacatureOverview.Api.Data;

namespace VacatureOverview.Api.Tests;

public class StartupTests
{
    [Fact]
    public async Task Root_serves_the_web_page()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Vacature-overzicht", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Database_is_migrated_on_startup()
    {
        using var factory = new ApiFactory();

        Assert.Empty(await PendingMigrations(factory));
    }

    [Fact]
    public async Task Migration_on_startup_can_be_turned_off()
    {
        using var factory = new ApiFactory();
        using var configured = factory.WithWebHostBuilder(b => b.UseSetting("Database:MigrateOnStartup", "false"));

        Assert.NotEmpty(await PendingMigrations(configured));
    }

    private static async Task<IEnumerable<string>> PendingMigrations(Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> factory)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<VacatureDbContext>().Database.GetPendingMigrationsAsync();
    }
}
