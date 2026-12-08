using VacancyOverview.Application.Companies;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

public sealed class CreateVacancyHandler(IVacancyRepository vacancies, ICompanyRepository companies)
{
    public async Task<VacancyResponse> HandleAsync(VacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = await LinkedCompany.CheckExistsAlongsideAsync(
            companies,
            request.CompanyId,
            () => Vacancy.Create(request.Title, request.Description, request.CompanyId, request.IsActive),
            cancellationToken);

        vacancies.Add(vacancy);
        await vacancies.SaveChangesAsync(cancellationToken);

        return VacancyResponse.From(vacancy);
    }
}
