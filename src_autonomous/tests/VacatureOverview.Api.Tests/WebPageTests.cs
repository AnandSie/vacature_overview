using System.Net.Http.Json;
using Microsoft.Playwright;
using VacatureOverview.Api.Contracts;

namespace VacatureOverview.Api.Tests;

/// <summary>User Stories 2 and 3 through the web page, in a real browser.</summary>
public sealed class WebPageTests : IAsyncLifetime
{
    private readonly BrowserHost _host = new();

    private IPage Page => _host.Page;

    public Task InitializeAsync() => _host.InitializeAsync();

    public Task DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task Overview_lists_only_companies_with_an_active_vacancy()
    {
        var hiring = await CreateCompany("Hiring BV");
        var closed = await CreateCompany("Closed BV");
        await CreateVacancy(hiring.Id, "Developer", isActive: true);
        await CreateVacancy(closed.Id, "Tester", isActive: false);

        await Page.GotoAsync("/");

        await Assertions.Expect(Page.Locator(".company h3")).ToHaveTextAsync(["Hiring BV"]);
        await Assertions.Expect(Page.Locator(".vacancy strong")).ToHaveTextAsync(["Developer"]);
    }

    [Fact]
    public async Task Creating_a_vacancy_adds_the_company_to_the_overview()
    {
        await CreateCompany("Acme BV");
        await Page.GotoAsync("/");
        await Assertions.Expect(Page.Locator("#overview-status")).ToHaveTextAsync("Er zijn op dit moment geen actieve vacatures.");

        await Page.SelectOptionAsync("#company", new SelectOptionValue { Label = "Acme BV" });
        await Page.FillAsync("#title", "Developer");
        await Page.ClickAsync("button[type=submit]");

        await Assertions.Expect(Page.Locator("#form-status")).ToHaveTextAsync("Vacature opgeslagen.");
        await Assertions.Expect(Page.Locator(".company h3")).ToHaveTextAsync(["Acme BV"]);
        await Assertions.Expect(Page.Locator("#title")).ToHaveValueAsync("");
    }

    [Fact]
    public async Task Title_is_required()
    {
        await CreateCompany("Acme BV");
        var posted = false;
        await Page.RouteAsync("**/api/**", async route =>
        {
            if (route.Request.Method == "POST")
            {
                Volatile.Write(ref posted, true);
                await route.AbortAsync();
            }
            else
            {
                await route.ContinueAsync();
            }
        });
        await Page.GotoAsync("/");

        await Page.SelectOptionAsync("#company", new SelectOptionValue { Label = "Acme BV" });
        await Page.FillAsync("#title", "   ");
        await Page.ClickAsync("button[type=submit]");

        await Assertions.Expect(Page.Locator("#form-status")).ToHaveTextAsync("Titel is verplicht.");
        Assert.False(Volatile.Read(ref posted));
    }

    [Fact]
    public async Task Says_there_are_no_companies_yet()
    {
        await Page.GotoAsync("/");
        await Page.FillAsync("#title", "Developer");
        await Page.ClickAsync("button[type=submit]");

        await Assertions.Expect(Page.Locator("#form-status")).ToHaveTextAsync("Er zijn nog geen bedrijven.");
    }

    [Fact]
    public async Task Server_validation_errors_are_shown_in_Dutch()
    {
        await CreateCompany("Acme BV");
        await Page.GotoAsync("/");

        await Page.SelectOptionAsync("#company", new SelectOptionValue { Label = "Acme BV" });
        await Page.FillAsync("#title", "Developer");
        await Page.EvalOnSelectorAsync("#description", "el => el.removeAttribute('maxlength')");
        await Page.FillAsync("#description", new string('a', 4001));
        await Page.ClickAsync("button[type=submit]");

        await Assertions.Expect(Page.Locator("#form-status")).ToHaveTextAsync("Omschrijving mag maximaal 4000 tekens hebben.");
    }

    [Fact]
    public async Task Deleted_company_is_explained_and_removed_from_the_page()
    {
        var gone = await CreateCompany("Gone BV");
        await CreateVacancy(gone.Id, "Developer", isActive: true);
        await Page.GotoAsync("/");
        await Page.SelectOptionAsync("#company", new SelectOptionValue { Label = "Gone BV" });
        await _host.Api.DeleteAsync($"/api/companies/{gone.Id}");

        await Page.FillAsync("#title", "Tester");
        await Page.ClickAsync("button[type=submit]");

        await Assertions.Expect(Page.Locator("#form-status")).ToHaveTextAsync("Dit bedrijf bestaat niet meer. Kies een ander bedrijf.");
        await Assertions.Expect(Page.Locator("#company option")).ToHaveCountAsync(1);
        await Assertions.Expect(Page.Locator(".company")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Deleted_company_is_explained_even_when_reloading_companies_fails()
    {
        var gone = await CreateCompany("Gone BV");
        await Page.GotoAsync("/");
        await Page.SelectOptionAsync("#company", new SelectOptionValue { Label = "Gone BV" });
        await _host.Api.DeleteAsync($"/api/companies/{gone.Id}");
        await Page.RouteAsync("**/api/companies", route => route.AbortAsync());

        await Page.FillAsync("#title", "Tester");
        await Page.ClickAsync("button[type=submit]");

        await Assertions.Expect(Page.Locator("#form-status")).ToContainTextAsync("Dit bedrijf bestaat niet meer.");
        await Assertions.Expect(Page.Locator("#form-status")).ToContainTextAsync("Kon de bedrijven niet laden");
    }

    [Fact]
    public async Task A_slow_older_company_list_does_not_overwrite_a_newer_one()
    {
        await CreateCompany("Acme BV");
        var calls = 0;
        var staleAnswered = new TaskCompletionSource();
        await Page.RouteAsync("**/api/companies", async route =>
        {
            if (Interlocked.Increment(ref calls) == 1)
            {
                // The page-load request answers late, with an outdated (empty) list.
                await Task.Delay(1_000);
                await route.FulfillAsync(new RouteFulfillOptions { Json = Array.Empty<object>() });
                staleAnswered.SetResult();
            }
            else
            {
                await route.ContinueAsync();
            }
        });
        await Page.GotoAsync("/");

        // Submitting with an empty list reloads the companies while the first load is still pending.
        await Page.ClickAsync("button[type=submit]");
        await Assertions.Expect(Page.Locator("#form-status")).ToHaveTextAsync("Kies een bedrijf.");

        // Only assert once the stale answer has arrived and the page has had time to handle it.
        await staleAnswered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await Page.EvaluateAsync("() => new Promise(resolve => setTimeout(resolve, 200))");
        await Assertions.Expect(Page.Locator("#company option")).ToHaveTextAsync(["Kies een bedrijf…", "Acme BV"]);
    }

    private async Task<CompanyResponse> CreateCompany(string name)
    {
        var response = await _host.Api.PostAsJsonAsync("/api/companies", new { name, address = "Coolsingel 1" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CompanyResponse>())!;
    }

    private async Task CreateVacancy(int companyId, string title, bool isActive)
    {
        var response = await _host.Api.PostAsJsonAsync("/api/vacancies", new { title, companyId, isActive });
        response.EnsureSuccessStatusCode();
    }
}
