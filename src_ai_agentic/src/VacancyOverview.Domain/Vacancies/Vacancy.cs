namespace VacancyOverview.Domain.Vacancies;

/// <summary>A job opening described by a title and a description.</summary>
public sealed class Vacancy
{
    public const int TitleMaximumLength = 200;
    public const int DescriptionMaximumLength = 4000;

    private Vacancy(Guid id, string title, string description)
    {
        Id = id;
        Title = title;
        Description = description;
    }

    // Used only when the persistence layer materialises a stored Vacancy.
    private Vacancy()
    {
        Title = null!;
        Description = null!;
    }

    public Guid Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }

    /// <summary>
    /// Creates a Vacancy with a new id. Every field is trimmed and checked; all failures are
    /// reported together in one <see cref="DomainValidationException"/>.
    /// </summary>
    public static Vacancy Create(string? title, string? description)
    {
        var (validTitle, validDescription) = Validate(title, description);
        return new Vacancy(Guid.NewGuid(), validTitle, validDescription);
    }

    /// <summary>
    /// Replaces the title and description, checked by exactly the same rules as <see cref="Create"/>.
    /// When any field fails, nothing changes.
    /// </summary>
    public void Update(string? title, string? description)
    {
        (Title, Description) = Validate(title, description);
    }

    private static (string Title, string Description) Validate(string? title, string? description)
    {
        var errors = new ValidationErrors();
        var validTitle = errors.RequiredText(title, "title", TitleMaximumLength);
        var validDescription = errors.RequiredText(description, "description", DescriptionMaximumLength);
        errors.ThrowIfAny();

        return (validTitle, validDescription);
    }
}
