using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VacatureOverview.Api.Data;

namespace VacatureOverview.Api.Tests;

/// <summary>Hosts the API against a private in-memory SQLite database, migrated like production.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly IInterceptor[] _interceptors;

    public ApiFactory(params IInterceptor[] interceptors)
    {
        _interceptors = interceptors;
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<VacatureDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<VacatureDbContext>>();
            services.AddDbContext<VacatureDbContext>(options => options.UseSqlite(_connection).AddInterceptors(_interceptors));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
