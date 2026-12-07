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

    [Fact]
    public async Task Listing_orders_vacancies_by_title_ignoring_case()
    {
        await CreateVacancy("Tester", "Tests the vacancy API.");
        await CreateVacancy("analyst", "Analyses vacancy requirements.");
        await CreateVacancy("Developer", "Builds the vacancy API.");

        var body = await _client.GetFromJsonAsync<JsonElement>("/vacancies");

        Assert.Equal(
            ["analyst", "Developer", "Tester"],
            body.EnumerateArray().Select(vacancy => vacancy.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task Updating_a_vacancy_returns_204_and_replaces_its_trimmed_title_and_description()
    {
        var id = await CreateVacancy("Backend developer", "Builds the vacancy API.");

        var response = await _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = "  Frontend developer ",
            description = "\tBuilds the backoffice screens.\n",
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var vacancy = await GetVacancy(id);
        Assert.Equal(id, vacancy.GetProperty("id").GetGuid());
        Assert.Equal("Frontend developer", vacancy.GetProperty("title").GetString());
        Assert.Equal("Builds the backoffice screens.", vacancy.GetProperty("description").GetString());
    }

    [Fact]
    public async Task An_invalid_update_returns_400_listing_every_failed_field_and_changes_nothing()
    {
        var id = await CreateVacancy("Backend developer", "Builds the vacancy API.");

        var response = await _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = new string('x', 201),
            description = "   ",
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(["description", "title"], await ErrorKeysOf(response));
        var vacancy = await GetVacancy(id);
        Assert.Equal("Backend developer", vacancy.GetProperty("title").GetString());
        Assert.Equal("Builds the vacancy API.", vacancy.GetProperty("description").GetString());
    }

    [Fact]
    public async Task An_update_with_an_empty_body_is_rejected_for_every_field()
    {
        var id = await CreateVacancy("Backend developer", "Builds the vacancy API.");

        var response = await _client.PutAsJsonAsync($"/vacancies/{id}", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["description", "isActive", "title"], await ErrorKeysOf(response));
    }

    [Fact]
    public async Task Updating_an_unknown_vacancy_returns_404_problem_details()
    {
        var response = await _client.PutAsJsonAsync($"/vacancies/{Guid.NewGuid()}", new
        {
            title = "Frontend developer",
            description = "Builds the backoffice screens.",
            isActive = false,
        });

        await AssertNotFoundProblem(response);
    }

    [Fact]
    public async Task Deleting_a_vacancy_returns_204_after_which_it_is_not_found()
    {
        var id = await CreateVacancy("Backend developer", "Builds the vacancy API.");

        var response = await _client.DeleteAsync($"/vacancies/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await AssertNotFoundProblem(await _client.GetAsync($"/vacancies/{id}"));
    }

    [Fact]
    public async Task Deleting_a_vacancy_leaves_the_other_vacancies_listed()
    {
        var deleted = await CreateVacancy("Backend developer", "Builds the vacancy API.");
        var kept = await CreateVacancy("Tester", "Tests the vacancy API.");

        await _client.DeleteAsync($"/vacancies/{deleted}");

        var body = await (await _client.GetAsync("/vacancies")).Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal([kept], body.EnumerateArray().Select(vacancy => vacancy.GetProperty("id").GetGuid()));
    }

    [Fact]
    public async Task Deleting_an_unknown_vacancy_returns_404_problem_details()
    {
        var response = await _client.DeleteAsync($"/vacancies/{Guid.NewGuid()}");

        await AssertNotFoundProblem(response);
    }

    private async Task<JsonElement> GetVacancy(Guid id)
    {
        var response = await _client.GetAsync($"/vacancies/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task AssertNotFoundProblem(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, body.GetProperty("status").GetInt32());
    }

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }

    private async Task<Guid> CreateVacancy(string title, string description)
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new { title, description, isActive = false });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
