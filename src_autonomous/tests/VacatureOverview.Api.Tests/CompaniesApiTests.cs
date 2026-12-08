using System.Net;
using System.Net.Http.Json;
using VacatureOverview.Api.Contracts;

namespace VacatureOverview.Api.Tests;

public class CompaniesApiTests : ApiTestBase
{
    [Fact]
    public async Task Create_then_get_returns_the_company()
    {
        var created = await CreateCompany("  Acme  ", " Coolsingel 1 ");

        var fetched = await Client.GetFromJsonAsync<CompanyResponse>($"/api/companies/{created.Id}");

        Assert.Equal(new CompanyResponse(created.Id, "Acme", "Coolsingel 1"), fetched);
    }

    [Fact]
    public async Task Create_returns_location_of_the_new_company()
    {
        var response = await Client.PostAsJsonAsync("/api/companies", new { name = "Acme", address = "Street 1" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CompanyResponse>();
        Assert.EndsWith($"/api/companies/{created!.Id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(null, "Street 1")]
    [InlineData("   ", "Street 1")]
    [InlineData("Acme", null)]
    [InlineData("Acme", "")]
    public async Task Create_requires_name_and_address(string? name, string? address)
    {
        var response = await Client.PostAsJsonAsync("/api/companies", new { name, address });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_rejects_a_name_that_is_too_long()
    {
        var response = await Client.PostAsJsonAsync("/api/companies", new { name = new string('a', 201), address = "Street 1" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_all_lists_companies_by_name()
    {
        await CreateCompany("Zeta");
        await CreateCompany("Alpha");

        var companies = await Client.GetFromJsonAsync<List<CompanyResponse>>("/api/companies");

        Assert.Equal(["Alpha", "Zeta"], companies!.Select(c => c.Name));
    }

    [Fact]
    public async Task Get_all_sorts_accented_names_alphabetically_ignoring_case()
    {
        await CreateCompany("Zeta");
        await CreateCompany("ölfb");
        await CreateCompany("Ölfa");
        await CreateCompany("apex");

        var companies = await Client.GetFromJsonAsync<List<CompanyResponse>>("/api/companies");

        Assert.Equal(["apex", "Ölfa", "ölfb", "Zeta"], companies!.Select(c => c.Name));
    }

    [Fact]
    public async Task Update_changes_name_and_address()
    {
        var company = await CreateCompany();

        var response = await Client.PutAsJsonAsync($"/api/companies/{company.Id}", new { name = "Acme BV", address = "Blaak 2" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetched = await Client.GetFromJsonAsync<CompanyResponse>($"/api/companies/{company.Id}");
        Assert.Equal(new CompanyResponse(company.Id, "Acme BV", "Blaak 2"), fetched);
    }

    [Fact]
    public async Task Update_validates_the_body()
    {
        var company = await CreateCompany();

        var response = await Client.PutAsJsonAsync($"/api/companies/{company.Id}", new { name = "", address = "Blaak 2" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_the_company_and_its_vacancies()
    {
        var company = await CreateCompany();
        var vacancy = await CreateVacancy(company.Id);

        var response = await Client.DeleteAsync($"/api/companies/{company.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync($"/api/companies/{company.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync($"/api/vacancies/{vacancy.Id}")).StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Unknown_company_returns_not_found(string method)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), "/api/companies/999");
        if (method == "PUT")
        {
            request.Content = JsonContent.Create(new { name = "Acme", address = "Street 1" });
        }

        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_vacancies_of_a_company_lists_only_its_vacancies()
    {
        var acme = await CreateCompany("Acme");
        var other = await CreateCompany("Other");
        await CreateVacancy(acme.Id, "Developer");
        await CreateVacancy(acme.Id, "Analyst", isActive: false);
        await CreateVacancy(other.Id, "Tester");

        var vacancies = await Client.GetFromJsonAsync<List<VacancyResponse>>($"/api/companies/{acme.Id}/vacancies");

        Assert.Equal(["Analyst", "Developer"], vacancies!.Select(v => v.Title));
    }

    [Fact]
    public async Task Get_vacancies_of_unknown_company_returns_not_found()
    {
        var response = await Client.GetAsync("/api/companies/999/vacancies");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_rejects_an_address_that_is_too_long()
    {
        var response = await Client.PostAsJsonAsync("/api/companies", new { name = "Acme", address = new string('a', 501) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
