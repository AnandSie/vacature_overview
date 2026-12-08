using System.Net;
using System.Net.Http.Json;
using VacatureOverview.Api.Contracts;

namespace VacatureOverview.Api.Tests;

public class VacanciesApiTests : ApiTestBase
{
    [Fact]
    public async Task Create_then_get_returns_the_vacancy()
    {
        var company = await CreateCompany();
        var created = await CreateVacancy(company.Id, " Developer ", " Builds things ", isActive: false);

        var fetched = await Client.GetFromJsonAsync<VacancyResponse>($"/api/vacancies/{created.Id}");

        Assert.Equal(new VacancyResponse(created.Id, "Developer", "Builds things", false, company.Id), fetched);
    }

    [Fact]
    public async Task Create_defaults_to_active()
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync("/api/vacancies", new { title = "Developer", companyId = company.Id });

        var created = await response.Content.ReadFromJsonAsync<VacancyResponse>();
        Assert.True(created!.IsActive);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_requires_a_title(string? title)
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync("/api/vacancies", new { title, description = "x", companyId = company.Id });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_stores_blank_description_as_null()
    {
        var company = await CreateCompany();

        var created = await CreateVacancy(company.Id, description: "   ");

        Assert.Null(created.Description);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999)]
    public async Task Create_rejects_an_unknown_company(int companyId)
    {
        var response = await Client.PostAsJsonAsync("/api/vacancies", new { title = "Developer", companyId });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_all_lists_every_vacancy()
    {
        var company = await CreateCompany();
        await CreateVacancy(company.Id, "B");
        await CreateVacancy(company.Id, "A", isActive: false);

        var vacancies = await Client.GetFromJsonAsync<List<VacancyResponse>>("/api/vacancies");

        Assert.Equal(["A", "B"], vacancies!.Select(v => v.Title));
    }

    [Fact]
    public async Task Update_replaces_the_vacancy()
    {
        var acme = await CreateCompany("Acme");
        var other = await CreateCompany("Other");
        var vacancy = await CreateVacancy(acme.Id);

        var response = await Client.PutAsJsonAsync($"/api/vacancies/{vacancy.Id}",
            new { title = "Lead", description = "Leads", companyId = other.Id, isActive = false });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetched = await Client.GetFromJsonAsync<VacancyResponse>($"/api/vacancies/{vacancy.Id}");
        Assert.Equal(new VacancyResponse(vacancy.Id, "Lead", "Leads", false, other.Id), fetched);
    }

    [Fact]
    public async Task Update_rejects_an_unknown_company()
    {
        var company = await CreateCompany();
        var vacancy = await CreateVacancy(company.Id);

        var response = await Client.PutAsJsonAsync($"/api/vacancies/{vacancy.Id}", new { title = "Lead", companyId = 999 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_removes_the_vacancy()
    {
        var company = await CreateCompany();
        var vacancy = await CreateVacancy(company.Id);

        var response = await Client.DeleteAsync($"/api/vacancies/{vacancy.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync($"/api/vacancies/{vacancy.Id}")).StatusCode);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task Unknown_vacancy_returns_not_found(string method)
    {
        var company = await CreateCompany();
        var request = new HttpRequestMessage(new HttpMethod(method), "/api/vacancies/999");
        if (method == "PUT")
        {
            request.Content = JsonContent.Create(new { title = "Lead", companyId = company.Id });
        }

        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_without_is_active_or_description_reactivates_and_clears_them()
    {
        var company = await CreateCompany();
        var vacancy = await CreateVacancy(company.Id, "Developer", "Writes code", isActive: false);

        await Client.PutAsJsonAsync($"/api/vacancies/{vacancy.Id}", new { title = "Developer", companyId = company.Id });

        var fetched = await Client.GetFromJsonAsync<VacancyResponse>($"/api/vacancies/{vacancy.Id}");
        Assert.Equal(new VacancyResponse(vacancy.Id, "Developer", null, true, company.Id), fetched);
    }

    [Fact]
    public async Task Create_rejects_a_description_that_is_too_long()
    {
        var company = await CreateCompany();

        var response = await Client.PostAsJsonAsync("/api/vacancies",
            new { title = "Developer", description = new string('a', 4001), companyId = company.Id });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Length_limits_apply_to_the_trimmed_text()
    {
        var company = await CreateCompany();
        var title = new string('a', 200);

        var created = await CreateVacancy(company.Id, $" {title} ");

        Assert.Equal(title, created.Title);
    }

    [Fact]
    public async Task Get_all_sorts_titles_case_insensitively()
    {
        var company = await CreateCompany();
        await CreateVacancy(company.Id, "beta");
        await CreateVacancy(company.Id, "Alpha");
        await CreateVacancy(company.Id, "Gamma");

        var vacancies = await Client.GetFromJsonAsync<List<VacancyResponse>>("/api/vacancies");

        Assert.Equal(["Alpha", "beta", "Gamma"], vacancies!.Select(v => v.Title));
    }
}
