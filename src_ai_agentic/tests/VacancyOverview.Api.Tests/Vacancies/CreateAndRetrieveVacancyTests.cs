using System.Net;
using System.Net.Http.Json;
using System.Text;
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

    private static object ValidVacancy() => Requests.Vacancy(title: "Backend developer", description: "Builds and maintains the vacancy API.");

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

    [Fact]
    public async Task A_created_vacancy_can_be_retrieved_at_its_location()
    {
        var created = await _client.PostAsJsonAsync("/vacancies", ValidVacancy());
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, body.GetProperty("id").GetGuid());
        Assert.Equal("Backend developer", body.GetProperty("title").GetString());
        Assert.Equal("Builds and maintains the vacancy API.", body.GetProperty("description").GetString());
    }

    [Fact]
    public async Task Retrieving_an_unknown_vacancy_returns_404_problem_details()
    {
        var response = await _client.GetAsync($"/vacancies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, body.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Creating_a_vacancy_trims_every_field()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(title: "  Backend developer ", description: "\tBuilds and maintains the vacancy API.\n"));

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Backend developer", body.GetProperty("title").GetString());
        Assert.Equal("Builds and maintains the vacancy API.", body.GetProperty("description").GetString());
    }

    [Theory]
    [InlineData("""{"title":"Backend developer","isActive":false}""")]
    [InlineData("""{"title":"Backend developer","description":null,"isActive":false}""")]
    [InlineData("""{"title":"Backend developer","description":" \t\n ","isActive":false}""")]
    public async Task A_vacancy_without_a_description_is_created_with_an_empty_description(string json)
    {
        var response = await _client.PostAsync("/vacancies", new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("description").GetString());
        var stored = await _client.GetFromJsonAsync<JsonElement>(response.Headers.Location);
        Assert.Equal("", stored.GetProperty("description").GetString());
    }

    [Fact]
    public async Task Invalid_input_returns_400_listing_every_failed_field_by_api_name()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(title: "   ", description: new string('x', 4001)));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(["description", "title"], await ErrorKeysOf(response));
    }

    [Fact]
    public async Task An_empty_body_is_rejected_by_the_domain_rules_for_every_required_field()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["isActive", "title"], await ErrorKeysOf(response));
    }

    [Theory]
    [InlineData(200, 4000)]
    [InlineData(200, 1)]
    [InlineData(1, 4000)]
    public async Task Fields_at_their_maximum_length_after_trimming_are_accepted(int titleLength, int descriptionLength)
    {
        var response = await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(title: $"  {new string('t', titleLength)}  ", description: $"  {new string('d', descriptionLength)}  "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(titleLength, body.GetProperty("title").GetString()!.Length);
        Assert.Equal(descriptionLength, body.GetProperty("description").GetString()!.Length);
    }

    [Theory]
    [InlineData("title", 201)]
    [InlineData("description", 4001)]
    public async Task A_field_one_over_its_maximum_length_is_rejected(string field, int length)
    {
        var tooLong = new string('x', length);
        var response = await _client.PostAsJsonAsync("/vacancies", field == "title"
            ? Requests.Vacancy(title: tooLong)
            : Requests.Vacancy(description: tooLong));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([field], await ErrorKeysOf(response));
    }

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }
}
