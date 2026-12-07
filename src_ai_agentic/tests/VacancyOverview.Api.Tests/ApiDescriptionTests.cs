using System.Net;

namespace VacancyOverview.Api.Tests;

public sealed class ApiDescriptionTests
{
    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task The_api_description_is_available_in_development(string path)
    {
        using var factory = new ApiFactory(environment: "Development");

        var response = await factory.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger/index.html")]
    public async Task The_api_description_is_not_available_outside_development(string path)
    {
        using var factory = new ApiFactory(environment: "Production");

        var response = await factory.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
