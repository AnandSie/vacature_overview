using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Companies;

public sealed class DeleteCompanyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public DeleteCompanyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Deleting_a_company_returns_204_after_which_it_is_not_found()
    {
        var id = await CreateCompany("Acme");

        var response = await _client.DeleteAsync($"/companies/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/companies/{id}")).StatusCode);
    }

    [Fact]
    public async Task Deleting_a_company_leaves_other_companies_in_place()
    {
        var deleted = await CreateCompany("Acme");
        await CreateCompany("Mango");

        await _client.DeleteAsync($"/companies/{deleted}");

        var body = await _client.GetFromJsonAsync<JsonElement>("/companies");
        Assert.Equal(["Mango"], body.EnumerateArray().Select(company => company.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Deleting_an_unknown_company_returns_404_problem_details()
    {
        var response = await _client.DeleteAsync($"/companies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, body.GetProperty("status").GetInt32());
    }

    private async Task<Guid> CreateCompany(string name)
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name,
            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
