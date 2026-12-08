using VacancyOverview.Application.Companies;
using VacancyOverview.Domain;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

/// <summary>
/// Creates a Vacancy that a Visitor submitted: linked to an existing Company and always inactive.
/// </summary>
public sealed class CreateVisitorVacancyHandler(IVacancyRepository vacancies, ICompanyRepository companies)
{
    /// <exception cref="DomainValidationException">
    /// One or more fields are invalid, keyed by <c>title</c>, <c>description</c> and <c>companyId</c>; a missing
    /// or unknown Company is reported under <c>companyId</c> together with the other fields.
    /// </exception>
    public async Task<VacancyResponse> HandleAsync(VisitorVacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = await LinkedCompany.CheckExistsAlongsideAsync(
            companies,
            request.CompanyId,
            () => Vacancy.CreateForVisitor(request.Title, request.Description, request.CompanyId),
            cancellationToken);

        vacancies.Add(vacancy);
        await vacancies.SaveChangesAsync(cancellationToken);

        return VacancyResponse.From(vacancy);
    }
}
