using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Vacancies;

public sealed class ListUpdateAndDeleteVacancyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public ListUpdateAndDeleteVacancyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Listing_vacancies_when_none_exist_returns_an_empty_list()
    {
        var response = await _client.GetAsync("/vacancies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        Assert.Equal(0, body.GetArrayLength());
    }

    [Fact]
    public async Task Listing_vacancies_returns_every_vacancy_ordered_by_title()
    {
        var tester = await CreateVacancy("Tester", "Tests the vacancy API.");
        var analyst = await CreateVacancy("Analyst", "Analyses vacancy requirements.");
        var developer = await CreateVacancy("Developer", "Builds the vacancy API.");

        var response = await _client.GetAsync("/vacancies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(
            [(analyst, "Analyst", "Analyses vacancy requirements."),
             (developer, "Developer", "Builds the vacancy API."),
             (tester, "Tester", "Tests the vacancy API.")],
            body.EnumerateArray().Select(vacancy => (
                vacancy.GetProperty("id").GetGuid(),
                vacancy.GetProperty("title").GetString(),
                vacancy.GetProperty("description").GetString())));
    }

    private async Task<Guid> CreateVacancy(string title, string description)
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new { title, description });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
