using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Playwright;
using VacatureOverview.Api.Data;

namespace VacatureOverview.Api.Tests;

/// <summary>
/// Runs the app on a real port with its own temporary database file (the browser sends requests in
/// parallel, which a shared in-memory connection can't take), plus a headless Chromium page.
/// Playwright's own Chromium is downloaded on first use; set PLAYWRIGHT_CHROMIUM_EXECUTABLE to use an
/// installed Chromium instead.
/// </summary>
public sealed class BrowserHost : IAsyncLifetime
{
    private readonly string _databaseFile = Path.Combine(Path.GetTempPath(), $"vacatures-{Guid.NewGuid():N}.db");
    private readonly Factory _factory;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    private HttpClient? _api;

    public BrowserHost() => _factory = new Factory($"Data Source={_databaseFile};Pooling=False");

    /// <summary>Client for arranging data through the API.</summary>
    public HttpClient Api => _api ?? throw new InvalidOperationException("Call InitializeAsync first.");

    public IPage Page { get; private set; } = null!;

    private static readonly string? ChromiumExecutable = Environment.GetEnvironmentVariable("PLAYWRIGHT_CHROMIUM_EXECUTABLE");

    /// <summary>Downloads Playwright's Chromium once per test run, unless an installed one is given.</summary>
    private static readonly Lazy<int> InstallBrowser = new(() =>
    {
        var exitCode = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        return exitCode == 0
            ? exitCode
            : throw new InvalidOperationException($"Installing Chromium for Playwright failed (exit code {exitCode}).");
    });

    public async Task InitializeAsync()
    {
        if (string.IsNullOrEmpty(ChromiumExecutable))
        {
            _ = InstallBrowser.Value;
        }

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            ExecutablePath = string.IsNullOrEmpty(ChromiumExecutable) ? null : ChromiumExecutable,
        });

        // Started only once the browser runs, so a browser failure leaves no server or database behind.
        _factory.UseKestrel(0);
        _factory.StartServer();
        _api = _factory.CreateClient();
        Page = await _browser.NewPageAsync(new BrowserNewPageOptions { BaseURL = _factory.ClientOptions.BaseAddress.ToString() });
        Page.SetDefaultTimeout(10_000);
    }

    public async Task DisposeAsync()
    {
        if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
        _api?.Dispose();
        await _factory.DisposeAsync();
        File.Delete(_databaseFile);
    }

    private sealed class Factory(string connectionString) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<VacatureDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<VacatureDbContext>>();
                services.AddDbContext<VacatureDbContext>(options => options.UseSqlite(connectionString));
            });
    }
}
