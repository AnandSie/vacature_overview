namespace VacancyOverview.Domain;

/// <summary>Collects rule failures across fields so they can be reported together.</summary>
internal sealed class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = new(StringComparer.Ordinal);

    /// <summary>
    /// Trims a required text field. Records an error when it is missing, blank, or longer
    /// than <paramref name="maximumLength"/> after trimming.
    /// </summary>
    /// <returns>The trimmed value; meaningless when an error was recorded.</returns>
    public string RequiredText(string? value, string field, int maximumLength)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            Add(field, $"The {field} field is required.");
        }
        else if (trimmed.Length > maximumLength)
        {
            Add(field, $"The {field} field must be at most {maximumLength} characters.");
        }

        return trimmed;
    }

    /// <summary>
    /// Trims an optional text field: missing or blank becomes <c>""</c>. Records an error when it is
    /// longer than <paramref name="maximumLength"/> after trimming.
    /// </summary>
    /// <returns>The trimmed value; meaningless when an error was recorded.</returns>
    public string OptionalText(string? value, string field, int maximumLength)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length > maximumLength)
        {
            Add(field, $"The {field} field must be at most {maximumLength} characters.");
        }

        return trimmed;
    }

    /// <summary>Records an error when a required value is missing.</summary>
    /// <returns>The value; meaningless when an error was recorded.</returns>
    public T Required<T>(T? value, string field)
        where T : struct
    {
        if (value is null)
        {
            Add(field, $"The {field} field is required.");
        }

        return value.GetValueOrDefault();
    }

    public void ThrowIfAny()
    {
        if (_errors.Count > 0)
        {
            throw new DomainValidationException(
                _errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray(), StringComparer.Ordinal));
        }
    }

    /// <summary>Records a failed rule for <paramref name="field"/>, keyed by its API name.</summary>
    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var messages))
        {
            messages = [];
            _errors[field] = messages;
        }

        messages.Add(message);
    }
}
