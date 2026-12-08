namespace VacancyOverview.Application.ActiveVacancies;

public sealed class ListCompaniesWithActiveVacanciesHandler(ICompaniesWithActiveVacanciesReader reader)
{
    /// <returns>Every Company with at least one Active Vacancy; empty when none qualifies.</returns>
    public Task<IReadOnlyList<CompanyWithActiveVacancies>> HandleAsync(CancellationToken cancellationToken) =>
        reader.ListAsync(cancellationToken);
}
