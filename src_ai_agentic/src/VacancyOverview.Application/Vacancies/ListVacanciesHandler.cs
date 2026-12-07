namespace VacancyOverview.Application.Vacancies;

public sealed class ListVacanciesHandler(IVacancyRepository vacancies)
{
    /// <returns>Every Vacancy, ordered by title; empty when none exist.</returns>
    public async Task<IReadOnlyList<VacancyResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var all = await vacancies.ListOrderedByTitleAsync(cancellationToken);
        return all.Select(VacancyResponse.From).ToList();
    }
}
