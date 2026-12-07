namespace VacancyOverview.Domain;

/// <summary>
/// Thrown when input breaks one or more domain rules. Carries every failed field at once,
/// keyed by the field's API name (for example <c>name</c> or <c>address.city</c>).
/// </summary>
public sealed class DomainValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("One or more validation errors occurred.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
