using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Companies;

public sealed class CreateAndRetrieveCompanyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public CreateAndRetrieveCompanyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    private static object ValidCompany() => new
    {
        name = "Acme",
        address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
    };

    [Fact]
    public async Task Creating_a_valid_company_returns_201_with_the_company_and_its_location()
    {
        var response = await _client.PostAsJsonAsync("/companies", ValidCompany());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("Acme", body.GetProperty("name").GetString());
        var address = body.GetProperty("address");
        Assert.Equal("Coolsingel", address.GetProperty("street").GetString());
        Assert.Equal("40", address.GetProperty("houseNumber").GetString());
        Assert.Equal("3011 AD", address.GetProperty("postalCode").GetString());
        Assert.Equal("Rotterdam", address.GetProperty("city").GetString());
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/companies/{id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_created_company_can_be_retrieved_at_its_location()
    {
        var created = await _client.PostAsJsonAsync("/companies", ValidCompany());
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, body.GetProperty("id").GetGuid());
        Assert.Equal("Acme", body.GetProperty("name").GetString());
        var address = body.GetProperty("address");
        Assert.Equal("Coolsingel", address.GetProperty("street").GetString());
        Assert.Equal("40", address.GetProperty("houseNumber").GetString());
        Assert.Equal("3011 AD", address.GetProperty("postalCode").GetString());
        Assert.Equal("Rotterdam", address.GetProperty("city").GetString());
    }

    [Fact]
    public async Task Retrieving_an_unknown_company_returns_404_problem_details()
    {
        var response = await _client.GetAsync($"/companies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, body.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Creating_a_company_trims_every_field()
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name = "  Acme ",
            address = new { street = " Coolsingel", houseNumber = "40 ", postalCode = " 3011 AD ", city = "\tRotterdam" },
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Acme", body.GetProperty("name").GetString());
        var address = body.GetProperty("address");
        Assert.Equal("Coolsingel", address.GetProperty("street").GetString());
        Assert.Equal("40", address.GetProperty("houseNumber").GetString());
        Assert.Equal("3011 AD", address.GetProperty("postalCode").GetString());
        Assert.Equal("Rotterdam", address.GetProperty("city").GetString());
    }

    [Fact]
    public async Task Invalid_input_returns_400_listing_every_failed_field_by_api_name()
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name = "   ",
            address = new { street = "", houseNumber = new string('9', 11), postalCode = (string?)null, city = "Rotterdam" },
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            ["address.houseNumber", "address.postalCode", "address.street", "name"],
            await ErrorKeysOf(response));
    }

    [Fact]
    public async Task An_empty_body_is_rejected_by_the_domain_rules_for_every_field()
    {
        var response = await _client.PostAsJsonAsync("/companies", new { });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            ["address.city", "address.houseNumber", "address.postalCode", "address.street", "name"],
            await ErrorKeysOf(response));
    }

    [Fact]
    public async Task A_company_with_a_name_over_its_maximum_length_is_rejected()
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name = new string('x', 201),
            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["name"], await ErrorKeysOf(response));
    }

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }
}
