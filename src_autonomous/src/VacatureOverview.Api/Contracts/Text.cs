namespace VacatureOverview.Api.Contracts;

internal static class Text
{
    /// <summary>Trims input; blank optional text is stored as null.</summary>
    public static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
