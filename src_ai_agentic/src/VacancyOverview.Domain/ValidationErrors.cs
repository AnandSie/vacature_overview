namespace VacancyOverview.Domain;

/// <summary>Collects rule failures across fields so they can be reported together.</summary>
internal sealed class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = new(StringComparer.Ordinal);

    /// <summary>
    /// Trims a required text field. Records an error when it is missing or blank.
    /// </summary>
    /// <returns>The trimmed value; meaningless when an error was recorded.</returns>
    public string RequiredText(string? value, string field)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            Add(field, $"The {field} field is required.");
        }

        return trimmed;
    }

    public void ThrowIfAny()
    {
        if (_errors.Count > 0)
        {
            throw new DomainValidationException(
                _errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray(), StringComparer.Ordinal));
        }
    }

    private void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var messages))
        {
            messages = [];
            _errors[field] = messages;
        }

        messages.Add(message);
    }
}
