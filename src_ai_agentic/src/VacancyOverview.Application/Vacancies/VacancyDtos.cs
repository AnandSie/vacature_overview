using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

// Request DTOs are deliberately nullable and carry no data annotations:
// every rule lives in the domain (ADR 0003).

/// <summary>The full state of a Vacancy as sent by the client.</summary>
public sealed record VacancyRequest(string? Title, string? Description);

public sealed record VacancyResponse(Guid Id, string Title, string Description)
{
    public static VacancyResponse From(Vacancy vacancy) => new(vacancy.Id, vacancy.Title, vacancy.Description);
}
