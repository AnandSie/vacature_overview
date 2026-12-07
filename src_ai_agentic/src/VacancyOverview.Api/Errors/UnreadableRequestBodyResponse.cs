using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VacancyOverview.Api.Errors;

/// <summary>
/// Answers a request body that cannot be read into a request DTO at all: missing, not JSON, not a
/// JSON object, or a field of the wrong JSON type. Request DTOs carry no data annotations
/// (ADR 0003), so these are the only errors MVC's model validation reports. They become a
/// <c>400</c> ValidationProblemDetails keyed by API field name (<c>companyId</c>,
/// <c>address.city</c>), or by <c>body</c> when the body as a whole is unreadable, with short
/// messages that do not expose internal type names. The domain rules never run for such a body,
/// so these errors are not merged with the domain's field errors.
/// </summary>
internal static class UnreadableRequestBodyResponse
{
    public const string BodyKey = "body";

    private const string JsonPathPrefix = "$.";
    private const string FieldMessage = "The value is not valid for this field.";
    private const string BodyMessage = "A JSON object is required as the request body.";

    public static IActionResult Create(ActionContext context)
    {
        // A field-level error (key "$.name") comes with a body-level one (the parameter itself
        // is then missing); only the field-level errors say what to fix.
        var fields = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 } && entry.Key.StartsWith(JsonPathPrefix, StringComparison.Ordinal))
            .Select(entry => ApiFieldName(entry.Key))
            .Distinct()
            .ToList();

        var errors = new ModelStateDictionary();
        if (fields.Count == 0)
        {
            errors.AddModelError(BodyKey, BodyMessage);
        }

        foreach (var field in fields)
        {
            errors.AddModelError(field, FieldMessage);
        }

        var problemDetails = context.HttpContext.RequestServices
            .GetRequiredService<ProblemDetailsFactory>()
            .CreateValidationProblemDetails(context.HttpContext, errors, StatusCodes.Status400BadRequest);

        return new BadRequestObjectResult(problemDetails)
        {
            ContentTypes = { "application/problem+json" },
        };
    }

    /// <summary>
    /// Turns a JSON path such as <c>$.Address.City</c> into the API field name <c>address.city</c>;
    /// the path keeps the client's casing, as JSON property names bind case-insensitively.
    /// </summary>
    private static string ApiFieldName(string jsonPath) =>
        string.Join('.', jsonPath[JsonPathPrefix.Length..].Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
