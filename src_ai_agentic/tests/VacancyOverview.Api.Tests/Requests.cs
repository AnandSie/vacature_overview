using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// Valid request bodies. A test passes only the fields it is about and every other field gets a valid value,
/// so a new required field is added here once instead of in every test.
/// </summary>
internal static class Requests
{
    public static object Company(
        string? name = "Acme",
        string? street = "Coolsingel",
        string? houseNumber = "40",
        string? postalCode = "3011 AD",
        string? city = "Rotterdam") =>
        new { name, address = new { street, houseNumber, postalCode, city } };

    public static object Vacancy(
        string? title = "Backend developer",
        string? description = "Builds the vacancy API.",
        Guid? companyId = null,
        bool isActive = false) =>
        new { title, description, companyId, isActive };

    /// <summary>POSTs <paramref name="request"/>, requires a <c>201</c> and returns the new id.</summary>
    public static async Task<Guid> PostCreatedAsync(this HttpClient client, string path, object request)
    {
        var response = await client.PostAsJsonAsync(path, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
