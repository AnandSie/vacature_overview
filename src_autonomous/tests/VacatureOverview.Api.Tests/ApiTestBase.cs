using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using VacatureOverview.Api.Contracts;

namespace VacatureOverview.Api.Tests;

public abstract class ApiTestBase : IDisposable
{
    private readonly ApiFactory _factory;

    protected ApiTestBase(params IInterceptor[] interceptors)
    {
        _factory = new ApiFactory(interceptors);
        Client = _factory.CreateClient();
    }

    protected HttpClient Client { get; }

    protected async Task<CompanyResponse> CreateCompany(string name = "Acme", string address = "Coolsingel 1, Rotterdam")
    {
        var response = await Client.PostAsJsonAsync("/api/companies", new { name, address });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CompanyResponse>())!;
    }

    protected async Task<VacancyResponse> CreateVacancy(int companyId, string title = "Developer", string? description = "C# developer", bool isActive = true)
    {
        var response = await Client.PostAsJsonAsync("/api/vacancies", new { title, description, companyId, isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<VacancyResponse>())!;
    }

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
        GC.SuppressFinalize(this);
    }
}
