using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Vacancies;

public sealed class LinkVacancyToCompanyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public LinkVacancyToCompanyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task A_vacancy_created_without_a_company_id_is_returned_unlinked()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Null, body.GetProperty("companyId").ValueKind);
    }

    [Fact]
    public async Task A_vacancy_created_with_a_null_company_id_is_unlinked()
    {
        var id = await CreateVacancy("Backend developer", companyId: null);

        var vacancy = await GetVacancy(id);
        Assert.Equal(JsonValueKind.Null, vacancy.GetProperty("companyId").ValueKind);
    }

    [Fact]
    public async Task A_vacancy_created_with_a_company_id_is_linked_to_that_company()
    {
        var acme = await CreateCompany("Acme");

        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId = acme,
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(acme, body.GetProperty("companyId").GetGuid());
        var stored = await GetVacancy(body.GetProperty("id").GetGuid());
        Assert.Equal(acme, stored.GetProperty("companyId").GetGuid());
    }

    [Fact]
    public async Task Listed_vacancies_show_which_company_each_is_linked_to()
    {
        var acme = await CreateCompany("Acme");
        var linked = await CreateVacancy("Backend developer", acme);
        var unlinked = await CreateVacancy("Tester", companyId: null);

        var body = await _client.GetFromJsonAsync<JsonElement>("/vacancies");

        Assert.Equal(
            [(linked, (Guid?)acme), (unlinked, null)],
            body.EnumerateArray().Select(vacancy => (
                vacancy.GetProperty("id").GetGuid(),
                CompanyIdOf(vacancy))));
    }

    [Fact]
    public async Task Creating_a_vacancy_linked_to_an_unknown_company_returns_400_on_company_id_and_creates_nothing()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId = Guid.NewGuid(),
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(["companyId"], await ErrorKeysOf(response));
        var all = await _client.GetFromJsonAsync<JsonElement>("/vacancies");
        Assert.Equal(0, all.GetArrayLength());
    }

    [Fact]
    public async Task An_unknown_company_is_reported_together_with_the_other_failed_fields()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = " ",
            description = "Builds the vacancy API.",
            companyId = Guid.NewGuid(),
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["companyId", "title"], await ErrorKeysOf(response));
    }

    [Fact]
    public async Task Updating_an_unlinked_vacancy_with_a_company_id_links_it()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", companyId: null);

        var response = await UpdateVacancy(id, acme);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(acme, CompanyIdOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Updating_a_linked_vacancy_with_another_company_id_relinks_it()
    {
        var acme = await CreateCompany("Acme");
        var mango = await CreateCompany("Mango");
        var id = await CreateVacancy("Backend developer", acme);

        var response = await UpdateVacancy(id, mango);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(mango, CompanyIdOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Updating_a_linked_vacancy_with_a_null_company_id_unlinks_it()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", acme);

        var response = await UpdateVacancy(id, companyId: null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(CompanyIdOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Updating_a_linked_vacancy_without_a_company_id_unlinks_it_because_put_replaces_everything()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", acme);

        var response = await _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(CompanyIdOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Updating_a_vacancy_with_an_unknown_company_id_returns_400_on_company_id_and_changes_nothing()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", acme);

        var response = await _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = "Frontend developer",
            description = "Builds the backoffice screens.",
            companyId = Guid.NewGuid(),
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["companyId"], await ErrorKeysOf(response));
        var vacancy = await GetVacancy(id);
        Assert.Equal("Backend developer", vacancy.GetProperty("title").GetString());
        Assert.Equal(acme, CompanyIdOf(vacancy));
    }

    [Fact]
    public async Task Updating_an_unknown_vacancy_returns_404_even_when_the_company_id_is_unknown_too()
    {
        var response = await UpdateVacancy(Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Deleting_a_company_also_deletes_the_vacancies_linked_to_it()
    {
        var acme = await CreateCompany("Acme");
        var first = await CreateVacancy("Backend developer", acme);
        var second = await CreateVacancy("Tester", acme);

        var response = await _client.DeleteAsync($"/companies/{acme}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/vacancies/{first}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/vacancies/{second}")).StatusCode);
    }

    [Fact]
    public async Task Deleting_a_company_leaves_unlinked_vacancies_and_those_of_other_companies_untouched()
    {
        var acme = await CreateCompany("Acme");
        var mango = await CreateCompany("Mango");
        await CreateVacancy("Backend developer", acme);
        var unlinked = await CreateVacancy("Designer", companyId: null);
        var ofMango = await CreateVacancy("Tester", mango);

        await _client.DeleteAsync($"/companies/{acme}");

        var body = await _client.GetFromJsonAsync<JsonElement>("/vacancies");
        Assert.Equal(
            [(unlinked, (Guid?)null), (ofMango, mango)],
            body.EnumerateArray().Select(vacancy => (
                vacancy.GetProperty("id").GetGuid(),
                CompanyIdOf(vacancy))));
    }

    [Fact]
    public async Task Deleting_a_linked_vacancy_leaves_its_company_untouched()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", acme);

        var response = await _client.DeleteAsync($"/vacancies/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var company = await _client.GetAsync($"/companies/{acme}");
        Assert.Equal(HttpStatusCode.OK, company.StatusCode);
        Assert.Equal("Acme", (await company.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("name").GetString());
    }

    private Task<HttpResponseMessage> UpdateVacancy(Guid id, Guid? companyId) =>
        _client.PutAsJsonAsync($"/vacancies/{id}", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId,
            isActive = false,
        });

    private static Guid? CompanyIdOf(JsonElement vacancy)
    {
        var companyId = vacancy.GetProperty("companyId");
        return companyId.ValueKind == JsonValueKind.Null ? null : companyId.GetGuid();
    }

    private async Task<JsonElement> GetVacancy(Guid id)
    {
        var response = await _client.GetAsync($"/vacancies/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }

    private async Task<Guid> CreateVacancy(string title, Guid? companyId)
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title,
            description = $"Works as {title}.",
            companyId,
            isActive = false,
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<Guid> CreateCompany(string name)
    {
        var response = await _client.PostAsJsonAsync("/companies", new
        {
            name,
            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
