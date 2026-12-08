using System.Net.Http.Json;
using VacatureOverview.Api.Contracts;

namespace VacatureOverview.Api.Tests;

/// <summary>User Story 2: companies with their vacancies, only when at least one is active.</summary>
public class OverviewApiTests : ApiTestBase
{
    [Fact]
    public async Task Shows_only_companies_with_an_active_vacancy()
    {
        var hiring = await CreateCompany("Hiring");
        var inactiveOnly = await CreateCompany("Inactive only");
        await CreateCompany("No vacancies");
        await CreateVacancy(hiring.Id, "Developer");
        await CreateVacancy(inactiveOnly.Id, "Closed", isActive: false);

        var overview = await Client.GetFromJsonAsync<List<CompanyOverviewResponse>>("/api/overview");

        var company = Assert.Single(overview!);
        Assert.Equal("Hiring", company.Name);
        Assert.Equal(hiring.Address, company.Address);
    }

    [Fact]
    public async Task Lists_only_the_active_vacancies_of_each_company()
    {
        var company = await CreateCompany();
        await CreateVacancy(company.Id, "Developer", "Writes code");
        await CreateVacancy(company.Id, "Closed", isActive: false);
        await CreateVacancy(company.Id, "Analyst", null);

        var overview = await Client.GetFromJsonAsync<List<CompanyOverviewResponse>>("/api/overview");

        var vacancies = Assert.Single(overview!).Vacancies;
        Assert.Equal(["Analyst", "Developer"], vacancies.Select(v => v.Title));
        Assert.Equal("Writes code", vacancies[1].Description);
    }

    [Fact]
    public async Task Orders_companies_by_name()
    {
        var zeta = await CreateCompany("Zeta");
        var alpha = await CreateCompany("Alpha");
        await CreateVacancy(zeta.Id);
        await CreateVacancy(alpha.Id);

        var overview = await Client.GetFromJsonAsync<List<CompanyOverviewResponse>>("/api/overview");

        Assert.Equal(["Alpha", "Zeta"], overview!.Select(c => c.Name));
    }

    [Fact]
    public async Task Orders_companies_case_insensitively()
    {
        var zeta = await CreateCompany("Zeta");
        var acme = await CreateCompany("acme BV");
        var eclair = await CreateCompany("Éclair");
        await CreateVacancy(zeta.Id);
        await CreateVacancy(acme.Id, "écrivain");
        await CreateVacancy(acme.Id, "Zanger");
        await CreateVacancy(acme.Id, "Danser");
        await CreateVacancy(eclair.Id);

        var overview = await Client.GetFromJsonAsync<List<CompanyOverviewResponse>>("/api/overview");

        Assert.Equal(["acme BV", "Éclair", "Zeta"], overview!.Select(c => c.Name));
        Assert.Equal(["Danser", "écrivain", "Zanger"], overview![0].Vacancies.Select(v => v.Title));
    }

    [Fact]
    public async Task Is_empty_when_nothing_is_active()
    {
        var company = await CreateCompany();
        await CreateVacancy(company.Id, isActive: false);

        var overview = await Client.GetFromJsonAsync<List<CompanyOverviewResponse>>("/api/overview");

        Assert.Empty(overview!);
    }
}
