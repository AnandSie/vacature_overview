namespace VacancyOverview.Application.Vacancies;

public sealed class UpdateVacancyHandler(IVacancyRepository vacancies)
{
    /// <summary>Replaces the full state of a Vacancy with the request.</summary>
    /// <returns><c>false</c> when no Vacancy has the given id.</returns>
    public async Task<bool> HandleAsync(Guid id, VacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = await vacancies.GetByIdAsync(id, cancellationToken);
        if (vacancy is null)
        {
            return false;
        }

        vacancy.Update(request.Title, request.Description);
        await vacancies.SaveChangesAsync(cancellationToken);
        return true;
    }
}
