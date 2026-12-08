namespace VacatureOverview.Api.Domain;

public class Vacancy
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    public int Id { get; set; }
    public required string Title { get; set; }

    /// <summary>
    /// Optional: User Story 3 makes only the title mandatory.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Only active vacancies are shown to web users (User Story 2).
    /// </summary>
    public bool IsActive { get; set; } = true;

    public int CompanyId { get; set; }
    public Company? Company { get; set; }
}
