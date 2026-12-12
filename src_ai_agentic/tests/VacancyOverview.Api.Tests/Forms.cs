using System.Net;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// Drives the HTML form pages like a browser: GET the page, then POST its fields with the anti-forgery
/// token from that page. The client keeps the anti-forgery cookie, because <c>ApiFactory.CreateClient()</c>
/// handles cookies.
/// </summary>
internal static class Forms
{
    private const string AntiForgeryField = "__RequestVerificationToken";

    /// <summary>
    /// The fields of the Visitor's Vacancy form. A test passes the fields it is about and every value it asserts
    /// on; the title gets a valid value and the description is left empty.
    /// </summary>
    public static Dictionary<string, string> Vacancy(Guid? companyId, string title = "Backend developer", string description = "") =>
        new()
        {
            ["title"] = title,
            ["description"] = description,
            ["companyId"] = companyId?.ToString() ?? "",
        };

    /// <summary>GETs an HTML page, requires a <c>200</c> and returns it parsed.</summary>
    public static async Task<IDocument> GetPageAsync(this HttpClient client, string path)
    {
        var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        return await ParseAsync(response);
    }

    /// <summary>
    /// GETs <paramref name="path"/>, then POSTs <paramref name="fields"/> to it with the page's anti-forgery
    /// token, as submitting its form would.
    /// </summary>
    public static async Task<HttpResponseMessage> PostFormAsync(
        this HttpClient client, string path, IReadOnlyDictionary<string, string> fields)
    {
        var page = await client.GetPageAsync(path);
        return await client.SubmitFormAsync(page, path, fields);
    }

    /// <summary>
    /// POSTs <paramref name="fields"/> to <paramref name="path"/> with the anti-forgery token of
    /// <paramref name="page"/>, loaded earlier, as submitting its form after the data behind it changed would.
    /// </summary>
    public static async Task<HttpResponseMessage> SubmitFormAsync(
        this HttpClient client, IDocument page, string path, IReadOnlyDictionary<string, string> fields)
    {
        var token = page.QuerySelector($"form input[name={AntiForgeryField}]")?.GetAttribute("value");
        Assert.NotNull(token);

        var withToken = new Dictionary<string, string>(fields) { [AntiForgeryField] = token };
        return await client.PostAsync(path, new FormUrlEncodedContent(withToken));
    }

    public static async Task<IDocument> ParseAsync(HttpResponseMessage response) =>
        await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
}
