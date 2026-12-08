using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VacancyOverview.Api.Tests.VacancyForm;

public sealed class VacancyFormTests : IDisposable
{
    private const string FormPath = "/vacancies/new";

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public VacancyFormTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task The_company_list_holds_every_company_ordered_by_name_ignoring_case_with_none_chosen()
    {
        var zeta = await CreateCompany("Zeta");
        var acme = await CreateCompany("acme");
        var mango = await CreateCompany("Mango");

        var page = await _client.GetPageAsync(FormPath);

        var companies = CompanyOptionsOf(page);
        Assert.Equal(["acme", "Mango", "Zeta"], companies.Select(option => option.TextContent.Trim()));
        Assert.Equal(
            [acme.ToString(), mango.ToString(), zeta.ToString()],
            companies.Select(option => option.GetAttribute("value")));
        Assert.Empty(page.QuerySelectorAll(".vacancy-form select[name=companyId] option[selected]"));
    }

    [Fact]
    public async Task With_no_companies_a_short_message_is_shown_instead_of_the_form()
    {
        var page = await _client.GetPageAsync(FormPath);

        Assert.Null(page.QuerySelector(".vacancy-form"));
        Assert.Equal("There are no companies yet.", page.QuerySelector(".no-companies")?.TextContent.Trim());
    }

    [Fact]
    public async Task The_message_for_no_companies_is_not_shown_when_a_company_exists()
    {
        await CreateCompany("Acme");

        var page = await _client.GetPageAsync(FormPath);

        Assert.Null(page.QuerySelector(".no-companies"));
        Assert.NotNull(page.QuerySelector(".vacancy-form"));
    }

    [Fact]
    public async Task The_form_is_available_outside_development_without_logging_in()
    {
        using var factory = new ApiFactory(environment: "Production");
        var client = factory.CreateClient();
        await client.PostCreatedAsync("/companies", Requests.Company(name: "Acme"));

        var page = await client.GetPageAsync(FormPath);

        Assert.NotNull(page.QuerySelector(".vacancy-form"));
    }

    [Fact]
    public async Task A_valid_submit_creates_an_inactive_vacancy_linked_to_the_chosen_company()
    {
        var acme = await CreateCompany("Acme");

        await _client.PostFormAsync(
            FormPath, Forms.Vacancy(acme, title: "Backend developer", description: "Builds the vacancy API."));

        var vacancy = Assert.Single(await ListVacancies());
        Assert.Equal("Backend developer", vacancy.GetProperty("title").GetString());
        Assert.Equal("Builds the vacancy API.", vacancy.GetProperty("description").GetString());
        Assert.Equal(acme, vacancy.GetProperty("companyId").GetGuid());
        Assert.False(vacancy.GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task A_vacancy_can_be_submitted_without_a_description()
    {
        var acme = await CreateCompany("Acme");

        await _client.PostFormAsync(FormPath, Forms.Vacancy(acme, description: ""));

        var vacancy = Assert.Single(await ListVacancies());
        Assert.Equal("", vacancy.GetProperty("description").GetString());
    }

    [Fact]
    public async Task A_submitted_title_and_description_are_stored_trimmed()
    {
        var acme = await CreateCompany("Acme");

        await _client.PostFormAsync(
            FormPath, Forms.Vacancy(acme, title: "  Backend developer ", description: "\tBuilds the vacancy API.\n"));

        var vacancy = Assert.Single(await ListVacancies());
        Assert.Equal("Backend developer", vacancy.GetProperty("title").GetString());
        Assert.Equal("Builds the vacancy API.", vacancy.GetProperty("description").GetString());
    }

    [Fact]
    public async Task A_title_and_description_at_their_maximum_length_are_accepted()
    {
        var acme = await CreateCompany("Acme");
        var title = new string('t', 200);
        var description = new string('d', 4000);

        await _client.PostFormAsync(FormPath, Forms.Vacancy(acme, title: title, description: description));

        var vacancy = Assert.Single(await ListVacancies());
        Assert.Equal(title, vacancy.GetProperty("title").GetString());
        Assert.Equal(description, vacancy.GetProperty("description").GetString());
    }

    [Fact]
    public async Task A_submitted_vacancy_does_not_appear_on_the_visitor_page()
    {
        var acme = await CreateCompany("Acme");

        await _client.PostFormAsync(FormPath, Forms.Vacancy(acme, title: "Backend developer"));

        var visitorPage = await _client.GetPageAsync("/");
        Assert.Empty(visitorPage.QuerySelectorAll(".company"));
        Assert.DoesNotContain("Backend developer", visitorPage.Body!.TextContent);
    }

    [Fact]
    public async Task A_valid_submit_redirects_back_to_the_form()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var acme = await client.PostCreatedAsync("/companies", Requests.Company(name: "Acme"));

        var response = await client.PostFormAsync(FormPath, Forms.Vacancy(acme));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(FormPath, response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task After_a_valid_submit_the_form_shows_a_confirmation_above_an_empty_form()
    {
        var acme = await CreateCompany("Acme");

        var response = await _client.PostFormAsync(
            FormPath, Forms.Vacancy(acme, title: "Backend developer", description: "Builds the vacancy API."));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await Forms.ParseAsync(response);
        Assert.Equal(
            "Your vacancy has been received. It will appear once it has been activated.",
            page.QuerySelector(".confirmation")?.TextContent.Trim());
        var form = page.QuerySelector(".vacancy-form")!;
        Assert.True(
            page.QuerySelector(".confirmation")!.CompareDocumentPosition(form).HasFlag(DocumentPositions.Following));
        Assert.Equal("", form.QuerySelector("input[name=title]")?.GetAttribute("value") ?? "");
        Assert.Equal("", form.QuerySelector("textarea[name=description]")?.TextContent);
        Assert.Empty(form.QuerySelectorAll("select[name=companyId] option[selected]"));
    }

    [Fact]
    public async Task The_confirmation_is_shown_only_once()
    {
        var acme = await CreateCompany("Acme");
        await _client.PostFormAsync(FormPath, Forms.Vacancy(acme));

        var page = await _client.GetPageAsync(FormPath);

        Assert.Null(page.QuerySelector(".confirmation"));
    }

    [Fact]
    public async Task The_form_shows_no_confirmation_before_a_submit()
    {
        await CreateCompany("Acme");

        var page = await _client.GetPageAsync(FormPath);

        Assert.Null(page.QuerySelector(".confirmation"));
    }

    [Fact]
    public async Task A_submit_without_an_anti_forgery_token_is_rejected_and_creates_nothing()
    {
        var acme = await CreateCompany("Acme");
        await _client.GetPageAsync(FormPath);

        var response = await _client.PostAsync(FormPath, new FormUrlEncodedContent(Forms.Vacancy(acme)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await ListVacancies());
    }

    [Fact]
    public async Task The_form_leaves_every_rule_to_the_server_and_uses_no_javascript()
    {
        await CreateCompany("Acme");

        var page = await _client.GetPageAsync(FormPath);

        var form = page.QuerySelector(".vacancy-form")!;
        Assert.NotNull(form.QuerySelector("input[name=title]"));
        Assert.NotNull(form.QuerySelector("textarea[name=description]"));
        Assert.Empty(form.QuerySelectorAll("[required], [maxlength]"));
        Assert.Empty(page.QuerySelectorAll("script"));
    }

    private async Task<JsonElement[]> ListVacancies() =>
        (await _client.GetFromJsonAsync<JsonElement[]>("/vacancies"))!;

    private static IElement[] CompanyOptionsOf(IDocument page) =>
        page.QuerySelectorAll(".vacancy-form select[name=companyId] option")
            .Where(option => option.GetAttribute("value") is { Length: > 0 })
            .ToArray();

    private Task<Guid> CreateCompany(string name) =>
        _client.PostCreatedAsync("/companies", Requests.Company(name: name));
}
