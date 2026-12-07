using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Vacancies;

public sealed class CreateAndRetrieveVacancyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public CreateAndRetrieveVacancyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    private static object ValidVacancy() => new
    {
        title = "Backend developer",
        description = "Builds and maintains the vacancy API.",
    };

    [Fact]
    public async Task Creating_a_valid_vacancy_returns_201_with_the_vacancy_and_its_location()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", ValidVacancy());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("Backend developer", body.GetProperty("title").GetString());
        Assert.Equal("Builds and maintains the vacancy API.", body.GetProperty("description").GetString());
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/vacancies/{id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }
}
