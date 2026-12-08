using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace VacatureOverview.Api.Tests;

/// <summary>
/// A row deleted by someone else between a request's checks and its save must give a 4xx, not a 500.
/// </summary>
public class ConcurrentDeleteTests : ApiTestBase
{
    private readonly RunSqlBeforeNextSave _interceptor;

    public ConcurrentDeleteTests()
        : this(new RunSqlBeforeNextSave())
    {
    }

    private ConcurrentDeleteTests(RunSqlBeforeNextSave interceptor)
        : base(interceptor) => _interceptor = interceptor;

    [Fact]
    public async Task Creating_a_vacancy_for_a_deleted_company_returns_not_found()
    {
        var company = await CreateCompany();
        _interceptor.Sql = $"DELETE FROM Companies WHERE Id = {company.Id}";

        var response = await Client.PostAsJsonAsync($"/api/companies/{company.Id}/vacancies", new { title = "Developer" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Backoffice_creating_a_vacancy_for_a_deleted_company_returns_bad_request()
    {
        var company = await CreateCompany();
        _interceptor.Sql = $"DELETE FROM Companies WHERE Id = {company.Id}";

        var response = await Client.PostAsJsonAsync("/api/vacancies", new { title = "Developer", companyId = company.Id });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Moving_a_vacancy_to_a_deleted_company_returns_bad_request()
    {
        var source = await CreateCompany("Source");
        var vacancy = await CreateVacancy(source.Id);
        var target = await CreateCompany("Target");
        _interceptor.Sql = $"DELETE FROM Companies WHERE Id = {target.Id}";

        var response = await Client.PutAsJsonAsync($"/api/vacancies/{vacancy.Id}", new { title = "Developer", companyId = target.Id });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Updating_a_deleted_vacancy_returns_not_found()
    {
        var company = await CreateCompany();
        var vacancy = await CreateVacancy(company.Id);
        _interceptor.Sql = $"DELETE FROM Vacancies WHERE Id = {vacancy.Id}";

        var response = await Client.PutAsJsonAsync($"/api/vacancies/{vacancy.Id}", new { title = "Lead", companyId = company.Id });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Updating_a_deleted_company_returns_not_found()
    {
        var company = await CreateCompany();
        _interceptor.Sql = $"DELETE FROM Companies WHERE Id = {company.Id}";

        var response = await Client.PutAsJsonAsync($"/api/companies/{company.Id}", new { name = "Acme BV", address = "Blaak 2" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unchanged_update_of_a_deleted_company_returns_not_found()
    {
        var company = await CreateCompany("Acme", "Street 1");
        _interceptor.Sql = $"DELETE FROM Companies WHERE Id = {company.Id}";

        var response = await Client.PutAsJsonAsync($"/api/companies/{company.Id}", new { name = "Acme", address = "Street 1" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unchanged_update_of_a_vacancy_whose_company_was_deleted_returns_not_found()
    {
        var company = await CreateCompany();
        var vacancy = await CreateVacancy(company.Id, "Developer", null);
        _interceptor.Sql = $"DELETE FROM Companies WHERE Id = {company.Id}";

        var response = await Client.PutAsJsonAsync($"/api/vacancies/{vacancy.Id}", new { title = "Developer", companyId = company.Id });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>Simulates a concurrent request: runs <see cref="Sql"/> once, just before the next save.</summary>
    private sealed class RunSqlBeforeNextSave : SaveChangesInterceptor
    {
        public string? Sql { get; set; }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (Sql is { } sql)
            {
                Sql = null;
                await eventData.Context!.Database.ExecuteSqlRawAsync(sql, cancellationToken);
            }

            return result;
        }
    }
}
