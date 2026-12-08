using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

// Request DTOs are deliberately nullable and carry no data annotations:
// every rule lives in the domain (ADR 0003).

/// <summary>
/// The full state of a Vacancy as sent by the client. A missing or <c>null</c>
/// <see cref="CompanyId"/> means the Vacancy is not linked to any Company. <see cref="IsActive"/>
/// is required, and only a linked Vacancy can be active.
/// </summary>
public sealed record VacancyRequest(string? Title, string? Description, Guid? CompanyId, bool? IsActive);

/// <summary>A Vacancy; <see cref="CompanyId"/> is <c>null</c> when it is not linked to any Company.</summary>
public sealed record VacancyResponse(Guid Id, string Title, string Description, Guid? CompanyId, bool IsActive)
{
    public static VacancyResponse From(Vacancy vacancy) =>
        new(vacancy.Id, vacancy.Title, vacancy.Description, vacancy.CompanyId, vacancy.IsActive);
}
