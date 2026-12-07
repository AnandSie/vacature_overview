namespace VacancyOverview.Application.Vacancies;

public sealed class GetVacancyHandler(IVacancyRepository vacancies)
{
    /// <returns>The Vacancy, or <c>null</c> when no Vacancy has the given id.</returns>
    public async Task<VacancyResponse?> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var vacancy = await vacancies.GetByIdAsync(id, cancellationToken);
        return vacancy is null ? null : VacancyResponse.From(vacancy);
    }
}
