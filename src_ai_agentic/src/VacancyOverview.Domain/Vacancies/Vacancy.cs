namespace VacancyOverview.Domain.Vacancies;

/// <summary>
/// A job opening described by a title and an optional description. It may be linked to one Company,
/// which it refers to by id only.
/// </summary>
public sealed class Vacancy
{
    public const int TitleMaximumLength = 200;
    public const int DescriptionMaximumLength = 4000;

    private Vacancy(Guid id, string title, string description, Guid? companyId, bool isActive)
    {
        Id = id;
        Title = title;
        Description = description;
        CompanyId = companyId;
        IsActive = isActive;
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

    /// <summary>The id of the Company this Vacancy is linked to, or <c>null</c> when it is unlinked.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Whether this is an Active Vacancy, shown to Visitors.</summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Creates a Vacancy with a new id, linked to <paramref name="companyId"/> or unlinked when it is
    /// <c>null</c>. Every text field is trimmed and checked; a missing or blank description is stored as
    /// <c>""</c>. <paramref name="isActive"/> is required, and only a linked Vacancy can be active. All
    /// failures are reported together in one <see cref="DomainValidationException"/>. Whether the Company
    /// exists is not checked here.
    /// </summary>
    public static Vacancy Create(string? title, string? description, Guid? companyId, bool? isActive)
    {
        var (validTitle, validDescription, validIsActive) = Validate(title, description, companyId, isActive);
        return new Vacancy(Guid.NewGuid(), validTitle, validDescription, companyId, validIsActive);
    }

    /// <summary>
    /// Creates a Vacancy as a Visitor submits it: it must be linked to <paramref name="companyId"/> and is
    /// always inactive, so it only reaches Visitors once a Backoffice Employee activates it. The title and
    /// description follow the same rules as <see cref="Create"/>; a missing Company is reported under
    /// <c>companyId</c> together with them. Whether the Company exists is not checked here.
    /// </summary>
    public static Vacancy CreateForVisitor(string? title, string? description, Guid? companyId)
    {
        var errors = new ValidationErrors();
        var validCompanyId = errors.Required(companyId, "companyId");
        var (validTitle, validDescription) = CheckText(errors, title, description);
        errors.ThrowIfAny();

        return new Vacancy(Guid.NewGuid(), validTitle, validDescription, validCompanyId, isActive: false);
    }

    /// <summary>
    /// Replaces the title, description, Company link and active state, checked by exactly the same
    /// rules as <see cref="Create"/>. A <c>null</c> <paramref name="companyId"/> unlinks the Vacancy,
    /// which is only allowed when it is also made inactive: a Vacancy never deactivates itself.
    /// When any field fails, nothing changes.
    /// </summary>
    public void Update(string? title, string? description, Guid? companyId, bool? isActive)
    {
        (Title, Description, IsActive) = Validate(title, description, companyId, isActive);
        CompanyId = companyId;
    }

    /// <summary>
    /// Checks every field <see cref="Create"/> and <see cref="Update"/> take and throws all failures together.
    /// </summary>
    private static (string Title, string Description, bool IsActive) Validate(
        string? title, string? description, Guid? companyId, bool? isActive)
    {
        var errors = new ValidationErrors();
        var (validTitle, validDescription) = CheckText(errors, title, description);
        var validIsActive = CheckActiveState(errors, companyId, isActive);
        errors.ThrowIfAny();

        return (validTitle, validDescription, validIsActive);
    }

    /// <summary>Checks the title and description every Vacancy has, adding any failures to <paramref name="errors"/>.</summary>
    private static (string Title, string Description) CheckText(
        ValidationErrors errors, string? title, string? description) =>
        (errors.RequiredText(title, "title", TitleMaximumLength),
            errors.OptionalText(description, "description", DescriptionMaximumLength));

    /// <summary>
    /// Checks that the active state is given and that only a linked Vacancy is active, adding any failures
    /// to <paramref name="errors"/>.
    /// </summary>
    private static bool CheckActiveState(ValidationErrors errors, Guid? companyId, bool? isActive)
    {
        var validIsActive = errors.Required(isActive, "isActive");
        if (validIsActive && companyId is null)
        {
            errors.Add("isActive", "An active Vacancy must be linked to a Company.");
        }

        return validIsActive;
    }
}
