using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace VacancyOverview.Api.Tests.VisitorPage;

public sealed class VisitorPageTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public VisitorPageTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task A_company_with_an_active_vacancy_is_shown_with_its_address_and_that_vacancy()
    {
        var acme = await CreateCompany("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");
        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);

        var page = await GetPage();

        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal("Acme", TextOf(company, ".company-name"));
        Assert.Equal("Coolsingel", TextOf(company, ".street"));
        Assert.Equal("40", TextOf(company, ".house-number"));
        Assert.Equal("3011 AD", TextOf(company, ".postal-code"));
        Assert.Equal("Rotterdam", TextOf(company, ".city"));
        var vacancy = Assert.Single(company.QuerySelectorAll(".vacancy"));
        Assert.Equal("Backend developer", TextOf(vacancy, ".vacancy-title"));
        Assert.Equal("Builds the vacancy API.", TextOf(vacancy, ".vacancy-description"));
    }

    [Fact]
    public async Task An_active_vacancy_without_a_description_is_shown_with_its_title_only()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Backend developer", "", acme, isActive: true);

        var page = await GetPage();

        var vacancy = Assert.Single(page.QuerySelectorAll(".company .vacancy"));
        Assert.Equal("Backend developer", TextOf(vacancy, ".vacancy-title"));
        Assert.Null(vacancy.QuerySelector(".vacancy-description"));
    }

    [Fact]
    public async Task A_company_with_active_and_inactive_vacancies_shows_only_its_active_ones()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Backend developer", acme, isActive: true);
        await CreateVacancy("Designer", acme, isActive: false);

        var page = await GetPage();

        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal(["Backend developer"], VacancyTitlesOf(company));
    }

    [Fact]
    public async Task Companies_with_only_inactive_vacancies_or_none_at_all_are_left_out()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Backend developer", acme, isActive: true);
        var initech = await CreateCompany("Initech");
        await CreateVacancy("Designer", initech, isActive: false);
        await CreateCompany("Globex");

        var page = await GetPage();

        Assert.Equal(["Acme"], CompanyNamesOf(page));
    }

    [Fact]
    public async Task Unlinked_vacancies_never_appear()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Backend developer", acme, isActive: true);
        await CreateVacancy("Tester", companyId: null, isActive: false);

        var page = await GetPage();

        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal(["Backend developer"], VacancyTitlesOf(company));
        Assert.DoesNotContain("Tester", page.Body!.TextContent);
    }

    [Fact]
    public async Task Companies_are_ordered_by_name_ignoring_case()
    {
        foreach (var name in new[] { "Zeta", "acme", "Mango" })
        {
            var company = await CreateCompany(name);
            await CreateVacancy("Backend developer", company, isActive: true);
        }

        var page = await GetPage();

        Assert.Equal(["acme", "Mango", "Zeta"], CompanyNamesOf(page));
    }

    [Fact]
    public async Task Vacancies_under_a_company_are_ordered_by_title_ignoring_case()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Tester", acme, isActive: true);
        await CreateVacancy("analyst", acme, isActive: true);
        await CreateVacancy("Developer", acme, isActive: true);

        var page = await GetPage();

        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal(["analyst", "Developer", "Tester"], VacancyTitlesOf(company));
    }

    [Fact]
    public async Task Markup_in_company_and_vacancy_content_is_shown_as_text()
    {
        var acme = await CreateCompany(
            "<b>Acme</b>",
            "<i>Coolsingel</i>",
            "<u>40</u>",
            "<q>301</q>",
            "<em>Rotterdam</em>");
        await CreateVacancy(
            "<h1>Developer</h1>",
            "<script>alert('x')</script> & more",
            acme,
            isActive: true);

        var page = await GetPage();

        Assert.Empty(page.QuerySelectorAll("script, b, i, u, q, em, .vacancy h1"));
        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal("<b>Acme</b>", TextOf(company, ".company-name"));
        Assert.Equal("<i>Coolsingel</i>", TextOf(company, ".street"));
        Assert.Equal("<u>40</u>", TextOf(company, ".house-number"));
        Assert.Equal("<q>301</q>", TextOf(company, ".postal-code"));
        Assert.Equal("<em>Rotterdam</em>", TextOf(company, ".city"));
        Assert.Equal("<h1>Developer</h1>", TextOf(company, ".vacancy-title"));
        Assert.Equal("<script>alert('x')</script> & more", TextOf(company, ".vacancy-description"));
    }

    [Fact]
    public async Task Line_breaks_in_a_vacancy_description_are_kept()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy(
            "Developer",
            "First line\nSecond <b>line</b>\r\nThird line",
            acme,
            isActive: true);

        var page = await GetPage();

        var description = Assert.Single(page.QuerySelectorAll(".vacancy-description"));
        Assert.Equal(2, description.QuerySelectorAll("br").Length);
        Assert.Empty(description.QuerySelectorAll("b"));
        Assert.Equal(
            ["First line", "Second <b>line</b>", "Third line"],
            description.ChildNodes
                .Where(node => node.NodeType == NodeType.Text)
                .Select(node => node.TextContent.Trim())
                .Where(text => text.Length > 0));
    }

    [Fact]
    public async Task Lone_carriage_returns_in_a_vacancy_description_are_kept_as_line_breaks()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Developer", "First line\rSecond line\rThird line", acme, isActive: true);

        var page = await GetPage();

        var description = Assert.Single(page.QuerySelectorAll(".vacancy-description"));
        Assert.Equal(2, description.QuerySelectorAll("br").Length);
        Assert.Equal(
            ["First line", "Second line", "Third line"],
            description.ChildNodes
                .Where(node => node.NodeType == NodeType.Text)
                .Select(node => node.TextContent.Trim())
                .Where(text => text.Length > 0));
    }

    [Fact]
    public async Task When_no_company_has_an_active_vacancy_a_short_message_is_shown()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Designer", acme, isActive: false);

        var page = await GetPage();

        Assert.Empty(page.QuerySelectorAll(".company"));
        Assert.Equal("There are no vacancies at the moment.", page.QuerySelector(".no-vacancies")?.TextContent.Trim());
    }

    [Fact]
    public async Task The_message_for_no_vacancies_is_not_shown_when_a_company_is_listed()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy("Backend developer", acme, isActive: true);

        var page = await GetPage();

        Assert.Null(page.QuerySelector(".no-vacancies"));
    }

    [Fact]
    public async Task The_page_shows_changes_made_through_the_api_the_next_time_it_is_loaded()
    {
        var acme = await CreateCompany("Acme");
        var vacancy = await CreateVacancy("Backend developer", acme, isActive: true);
        Assert.Equal(["Acme"], CompanyNamesOf(await GetPage()));

        var response = await _client.PutAsJsonAsync($"/vacancies/{vacancy}", Requests.Vacancy(companyId: acme, isActive: false));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.Empty(CompanyNamesOf(await GetPage()));
    }

    [Fact]
    public async Task The_page_links_to_the_form_for_creating_a_vacancy()
    {
        var page = await GetPage();

        Assert.Equal("/vacancies/new", page.QuerySelector("a.create-vacancy")?.GetAttribute("href"));
    }

    [Fact]
    public async Task The_page_is_available_outside_development()
    {
        using var factory = new ApiFactory(environment: "Production");
        var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    private static string[] CompanyNamesOf(IDocument page) =>
        page.QuerySelectorAll(".company .company-name").Select(name => name.TextContent.Trim()).ToArray();

    private static string[] VacancyTitlesOf(IElement company) =>
        company.QuerySelectorAll(".vacancy .vacancy-title").Select(title => title.TextContent.Trim()).ToArray();

    private async Task<IDocument> GetPage()
    {
        var response = await _client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        return await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
    }

    private static string? TextOf(IElement element, string selector) =>
        element.QuerySelector(selector)?.TextContent.Trim();

    private Task<Guid> CreateVacancy(string title, Guid? companyId, bool isActive) =>
        _client.PostCreatedAsync("/vacancies", Requests.Vacancy(title: title, companyId: companyId, isActive: isActive));

    private Task<Guid> CreateVacancy(string title, string description, Guid? companyId, bool isActive) =>
        _client.PostCreatedAsync("/vacancies", Requests.Vacancy(title: title, description: description, companyId: companyId, isActive: isActive));

    private Task<Guid> CreateCompany(
        string name,
        string street = "Coolsingel",
        string houseNumber = "40",
        string postalCode = "3011 AD",
        string city = "Rotterdam") =>
        _client.PostCreatedAsync("/companies", Requests.Company(name: name, street: street, houseNumber: houseNumber, postalCode: postalCode, city: city));
}
