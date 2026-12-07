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

    private async Task<IDocument> GetPage()
    {
        var response = await _client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        return await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
    }

    private static string? TextOf(IElement element, string selector) =>
        element.QuerySelector(selector)?.TextContent.Trim();

    private async Task CreateVacancy(string title, string description, Guid? companyId, bool isActive)
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new { title, description, companyId, isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task<Guid> CreateCompany(
        string name,
        string street = "Coolsingel",
        string houseNumber = "40",
        string postalCode = "3011 AD",
        string city = "Rotterdam")
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name,
            address = new { street, houseNumber, postalCode, city },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
