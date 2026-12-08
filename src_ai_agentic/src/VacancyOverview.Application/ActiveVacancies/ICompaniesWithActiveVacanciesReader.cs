namespace VacancyOverview.Application.ActiveVacancies;

/// <summary>
/// Reads what Visitors may see. Separate from the backoffice repositories, which return every record.
/// </summary>
public interface ICompaniesWithActiveVacanciesReader
{
    /// <returns>
    /// Every Company with at least one Active Vacancy, each holding only its Active Vacancies.
    /// </returns>
    Task<IReadOnlyList<CompanyWithActiveVacancies>> ListAsync(CancellationToken cancellationToken);
}
