namespace VacatureOverview.Api.Contracts;

internal static class Text
{
    /// <summary>Blank optional text is stored as null.</summary>
    public static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
