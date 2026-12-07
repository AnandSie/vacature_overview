using VacancyOverview.Application.Companies;

namespace VacancyOverview.Application.Vacancies;

public sealed class UpdateVacancyHandler(IVacancyRepository vacancies, ICompanyRepository companies)
{
    /// <summary>
    /// Replaces the full state of a Vacancy with the request; a missing or <c>null</c> companyId unlinks it.
    /// </summary>
    /// <returns><c>false</c> when no Vacancy has the given id.</returns>
    public async Task<bool> HandleAsync(Guid id, VacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = await vacancies.GetByIdAsync(id, cancellationToken);
        if (vacancy is null)
        {
            return false;
        }

        // A rejected change is never saved: the tracked Vacancy is discarded with the request.
        await LinkedCompany.CheckedAsync(
            companies,
            request.CompanyId,
            () =>
            {
                vacancy.Update(request.Title, request.Description, request.CompanyId);
                return vacancy;
            },
            cancellationToken);

        await vacancies.SaveChangesAsync(cancellationToken);
        return true;
    }
}
