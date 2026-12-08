using System.ComponentModel.DataAnnotations;
using VacatureOverview.Api.Domain;

namespace VacatureOverview.Api.Contracts;

/// <summary>Body for creating or replacing a vacancy (backoffice).</summary>
public record VacancyRequest(
    [Required, StringLength(Vacancy.TitleMaxLength)] string Title,
    [StringLength(Vacancy.DescriptionMaxLength)] string? Description,
    [Range(1, int.MaxValue)] int CompanyId,
    bool IsActive = true);

/// <summary>Body for creating a vacancy under a company (web user, User Story 3).</summary>
public record CompanyVacancyRequest(
    [Required, StringLength(Vacancy.TitleMaxLength)] string Title,
    [StringLength(Vacancy.DescriptionMaxLength)] string? Description);

public record VacancyResponse(int Id, string Title, string? Description, bool IsActive, int CompanyId)
{
    public static VacancyResponse From(Vacancy vacancy) =>
        new(vacancy.Id, vacancy.Title, vacancy.Description, vacancy.IsActive, vacancy.CompanyId);
}
