using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Vacancies;

public sealed class MarkVacancyActiveTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public MarkVacancyActiveTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_linked_vacancy_is_created_with_the_active_state_it_was_sent(bool isActive)
    {
        var acme = await CreateCompany("Acme");

        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId = acme,
            isActive,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(isActive, body.GetProperty("isActive").GetBoolean());
        Assert.Equal(isActive, IsActiveOf(await GetVacancy(body.GetProperty("id").GetGuid())));
    }

    [Fact]
    public async Task Listed_vacancies_show_whether_each_is_active_inactive_ones_included()
    {
        var acme = await CreateCompany("Acme");
        var active = await CreateVacancy("Backend developer", acme, isActive: true);
        var inactive = await CreateVacancy("Designer", acme, isActive: false);
        var unlinked = await CreateVacancy("Tester", companyId: null, isActive: false);

        var body = await _client.GetFromJsonAsync<JsonElement>("/vacancies");

        Assert.Equal(
            [(active, true), (inactive, false), (unlinked, false)],
            body.EnumerateArray().Select(vacancy => (vacancy.GetProperty("id").GetGuid(), IsActiveOf(vacancy))));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Updating_a_linked_vacancy_replaces_its_active_state(bool before, bool after)
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", acme, before);

        var response = await UpdateVacancy(id, acme, after);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(after, IsActiveOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Creating_a_vacancy_without_an_active_state_returns_400_on_is_active_with_the_other_failed_fields()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = " ",
            description = "Builds the vacancy API.",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(["isActive", "title"], await ErrorKeysOf(response));
        Assert.Equal(0, (await _client.GetFromJsonAsync<JsonElement>("/vacancies")).GetArrayLength());
    }

    [Fact]
    public async Task Updating_a_vacancy_without_an_active_state_returns_400_on_is_active_and_changes_nothing()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", acme, isActive: true);

        var response = await _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = "Frontend developer",
            description = "Builds the backoffice screens.",
            companyId = acme,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["isActive"], await ErrorKeysOf(response));
        var vacancy = await GetVacancy(id);
        Assert.Equal("Backend developer", vacancy.GetProperty("title").GetString());
        Assert.True(IsActiveOf(vacancy));
    }

    private Task<HttpResponseMessage> UpdateVacancy(Guid id, Guid? companyId, bool isActive) =>
        _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId,
            isActive,
        });

    private async Task<Guid> CreateVacancy(string title, Guid? companyId, bool isActive)
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title,
            description = $"Works as {title}.",
            companyId,
            isActive,
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }

    private static bool IsActiveOf(JsonElement vacancy) => vacancy.GetProperty("isActive").GetBoolean();

    private async Task<JsonElement> GetVacancy(Guid id)
    {
        var response = await _client.GetAsync($"/vacancies/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<Guid> CreateCompany(string name)
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name,
            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
