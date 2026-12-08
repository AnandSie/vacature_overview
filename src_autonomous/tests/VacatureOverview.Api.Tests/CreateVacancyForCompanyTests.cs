using System.Net;
using System.Net.Http.Json;
using VacatureOverview.Api.Contracts;

namespace VacatureOverview.Api.Tests;

/// <summary>User Story 3: a web user creates a vacancy for a company; only the title is required.</summary>
public class CreateVacancyForCompanyTests : ApiTestBase
{
    [Fact]
    public async Task Title_alone_is_enough()
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync($"/api/companies/{company.Id}/vacancies", new { title = "Developer" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<VacancyResponse>();
        Assert.Equal(new VacancyResponse(created!.Id, "Developer", null, true, company.Id), created);
        Assert.EndsWith($"/api/vacancies/{created.Id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task New_vacancy_makes_the_company_appear_in_the_overview()
    {
        var company = await CreateCompany();

        await Client.PostAsJsonAsync($"/api/companies/{company.Id}/vacancies", new { title = "Developer", description = "Writes code" });

        var overview = await Client.GetFromJsonAsync<List<CompanyOverviewResponse>>("/api/overview");
        var vacancy = Assert.Single(Assert.Single(overview!).Vacancies);
        Assert.Equal(("Developer", "Writes code"), (vacancy.Title, vacancy.Description));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Title_is_required(string? title)
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync($"/api/companies/{company.Id}/vacancies", new { title, description = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_company_returns_not_found()
    {
        var response = await Client.PostAsJsonAsync("/api/companies/999/vacancies", new { title = "Developer" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Blank_description_is_stored_as_null()
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync($"/api/companies/{company.Id}/vacancies", new { title = "Developer", description = "  " });

        var created = await response.Content.ReadFromJsonAsync<VacancyResponse>();
        Assert.Null(created!.Description);
    }

    [Fact]
    public async Task Description_that_is_too_long_is_rejected()
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync($"/api/companies/{company.Id}/vacancies",
            new { title = "Developer", description = new string('a', 4001) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
