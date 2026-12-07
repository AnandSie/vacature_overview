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
}
