using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Companies;

public sealed class ListCompaniesTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public ListCompaniesTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Listing_when_no_companies_exist_returns_200_with_an_empty_list()
    {
        var response = await _client.GetAsync("/companies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, body.ValueKind);
        Assert.Equal(0, body.GetArrayLength());
    }

    [Fact]
    public async Task Listing_returns_every_company_ordered_by_name()
    {
        await CreateCompany("Zeta", "Coolsingel", "40", "3011 AD", "Rotterdam");
        await CreateCompany("Acme", "Damrak", "1", "1012 LG", "Amsterdam");
        await CreateCompany("Mango", "Neude", "11", "3512 AE", "Utrecht");

        var response = await _client.GetAsync("/companies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(
            ["Acme", "Mango", "Zeta"],
            body.EnumerateArray().Select(company => company.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Listing_orders_companies_by_name_ignoring_case()
    {
        await CreateCompany("Zeta", "Coolsingel", "40", "3011 AD", "Rotterdam");
        await CreateCompany("acme", "Damrak", "1", "1012 LG", "Amsterdam");
        await CreateCompany("Mango", "Neude", "11", "3512 AE", "Utrecht");

        var body = await _client.GetFromJsonAsync<JsonElement>("/companies");

        Assert.Equal(
            ["acme", "Mango", "Zeta"],
            body.EnumerateArray().Select(company => company.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Each_listed_company_has_its_id_and_address()
    {
        var id = await CreateCompany("Acme", "Damrak", "1", "1012 LG", "Amsterdam");

        var body = await _client.GetFromJsonAsync<JsonElement>("/companies");

        var company = Assert.Single(body.EnumerateArray());
        Assert.Equal(id, company.GetProperty("id").GetGuid());
        Assert.Equal("Acme", company.GetProperty("name").GetString());
        var address = company.GetProperty("address");
        Assert.Equal("Damrak", address.GetProperty("street").GetString());
        Assert.Equal("1", address.GetProperty("houseNumber").GetString());
        Assert.Equal("1012 LG", address.GetProperty("postalCode").GetString());
        Assert.Equal("Amsterdam", address.GetProperty("city").GetString());
    }

    private async Task<Guid> CreateCompany(string name, string street, string houseNumber, string postalCode, string city)
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name,
            address = new { street, houseNumber, postalCode, city },
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
