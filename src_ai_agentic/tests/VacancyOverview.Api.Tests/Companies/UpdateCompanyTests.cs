using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Companies;

public sealed class UpdateCompanyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public UpdateCompanyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Updating_a_company_returns_204_and_its_new_values_are_retrieved_afterwards()
    {
        var id = await CreateCompany();

        var response = await _client.PutAsJsonAsync($"/companies/{id}", new
        {
            name = " Acme Holding ",
            address = new { street = "Damrak", houseNumber = "1", postalCode = "1012 LG", city = "Amsterdam " },
        });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var body = await _client.GetFromJsonAsync<JsonElement>($"/companies/{id}");
        Assert.Equal(id, body.GetProperty("id").GetGuid());
        Assert.Equal("Acme Holding", body.GetProperty("name").GetString());
        var address = body.GetProperty("address");
        Assert.Equal("Damrak", address.GetProperty("street").GetString());
        Assert.Equal("1", address.GetProperty("houseNumber").GetString());
        Assert.Equal("1012 LG", address.GetProperty("postalCode").GetString());
        Assert.Equal("Amsterdam", address.GetProperty("city").GetString());
    }

    [Fact]
    public async Task An_invalid_update_returns_400_listing_every_failed_field_by_api_name()
    {
        var id = await CreateCompany();

        var response = await _client.PutAsJsonAsync($"/companies/{id}", new
        {
            name = new string('x', 201),
            address = new { street = " ", houseNumber = "40", postalCode = (string?)null, city = new string('x', 101) },
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            ["address.city", "address.postalCode", "address.street", "name"],
            await ErrorKeysOf(response));
    }

    [Fact]
    public async Task An_update_without_an_address_is_rejected_for_every_address_field()
    {
        var id = await CreateCompany();

        var response = await _client.PutAsJsonAsync($"/companies/{id}", new { name = "Acme Holding" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            ["address.city", "address.houseNumber", "address.postalCode", "address.street"],
            await ErrorKeysOf(response));
    }

    [Fact]
    public async Task A_rejected_update_leaves_the_stored_company_unchanged()
    {
        var id = await CreateCompany();

        await _client.PutAsJsonAsync($"/companies/{id}", new
        {
            name = "Acme Holding",
            address = new { street = "Damrak", houseNumber = "1", postalCode = "1012 LG", city = "" },
        });

        var body = await _client.GetFromJsonAsync<JsonElement>($"/companies/{id}");
        Assert.Equal("Acme", body.GetProperty("name").GetString());
        var address = body.GetProperty("address");
        Assert.Equal("Coolsingel", address.GetProperty("street").GetString());
        Assert.Equal("40", address.GetProperty("houseNumber").GetString());
        Assert.Equal("3011 AD", address.GetProperty("postalCode").GetString());
        Assert.Equal("Rotterdam", address.GetProperty("city").GetString());
    }

    [Fact]
    public async Task Updating_an_unknown_company_returns_404_problem_details()
    {
        var response = await _client.PutAsJsonAsync($"/companies/{Guid.NewGuid()}", new
        {
            name = "Acme",
            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
        });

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

    private async Task<Guid> CreateCompany()
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name = "Acme",
            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
