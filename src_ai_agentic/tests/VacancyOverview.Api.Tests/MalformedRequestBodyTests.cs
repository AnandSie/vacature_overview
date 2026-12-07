using System.Net;
using System.Text;
using System.Text.Json;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// Bodies that cannot be read into a request at all never reach the domain rules. They are still
/// answered with a 400 ValidationProblemDetails keyed by API field name, without internals.
/// </summary>
public sealed class MalformedRequestBodyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public MalformedRequestBodyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Theory]
    [InlineData("/vacancies", """{"title":"Tester","description":"Tests.","companyId":"not-a-guid","isActive":false}""", "companyId")]
    [InlineData("/vacancies", """{"title":"Tester","description":"Tests.","CompanyId":"not-a-guid","isActive":false}""", "companyId")]
    [InlineData("/vacancies", """{"title":5,"description":"Tests.","isActive":false}""", "title")]
    [InlineData("/vacancies", """{"title":"Tester","description":"Tests.","isActive":"true"}""", "isActive")]
    [InlineData("/vacancies", """{"title":"Tester","description":"Tests.","isActive":1}""", "isActive")]
    [InlineData("/companies", """{"name":5}""", "name")]
    [InlineData("/companies", """{"name":"Acme","address":5}""", "address")]
    [InlineData("/companies", """{"name":"Acme","address":{"city":5}}""", "address.city")]
    [InlineData("/companies", """{"name": }""", "name")]
    public async Task A_field_of_the_wrong_json_type_is_reported_under_its_api_name(
        string url, string json, string field)
    {
        var response = await Post(url, json);

        var errors = await ValidationErrorsOf(response);
        Assert.Equal([field], errors.Keys);
        Assert.Equal(["The value is not valid for this field."], errors[field]);
    }

    [Theory]
    [InlineData("/vacancies", "")]
    [InlineData("/vacancies", "null")]
    [InlineData("/vacancies", "[]")]
    [InlineData("/vacancies", "{")]
    [InlineData("/companies", "")]
    [InlineData("/companies", "\"Acme\"")]
    public async Task A_missing_or_unreadable_body_is_reported_as_a_body_error(string url, string json)
    {
        var response = await Post(url, json);

        var errors = await ValidationErrorsOf(response);
        Assert.Equal(["body"], errors.Keys);
        Assert.Equal(["A JSON object is required as the request body."], errors["body"]);
    }

    private Task<HttpResponseMessage> Post(string url, string json) =>
        _client.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

    private static async Task<Dictionary<string, string[]>> ValidationErrorsOf(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var raw = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("VacancyOverview.", raw);
        Assert.DoesNotContain("System.", raw);
        Assert.DoesNotContain("Path:", raw);

        var body = JsonDocument.Parse(raw).RootElement;
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().ToDictionary(
            error => error.Name,
            error => error.Value.EnumerateArray().Select(message => message.GetString()!).ToArray());
    }
}
