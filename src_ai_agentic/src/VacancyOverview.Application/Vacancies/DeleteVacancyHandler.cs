namespace VacancyOverview.Application.Vacancies;

public sealed class DeleteVacancyHandler(IVacancyRepository vacancies)
{
    /// <returns><c>false</c> when no Vacancy has the given id.</returns>
    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var vacancy = await vacancies.GetByIdAsync(id, cancellationToken);
        if (vacancy is null)
        {
            return false;
        }

        vacancies.Remove(vacancy);
        await vacancies.SaveChangesAsync(cancellationToken);
        return true;
    }
}
