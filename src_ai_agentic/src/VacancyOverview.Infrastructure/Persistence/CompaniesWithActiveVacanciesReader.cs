using Microsoft.EntityFrameworkCore;
using VacancyOverview.Application.ActiveVacancies;
using VacancyOverview.Application.Companies;

namespace VacancyOverview.Infrastructure.Persistence;

internal sealed class CompaniesWithActiveVacanciesReader(VacancyOverviewDbContext dbContext)
    : ICompaniesWithActiveVacanciesReader
{
    // NOCASE sorts names and titles ignoring case, as in the Story 1 lists ("acme" before "Zeta"); SQLite folds ASCII letters only.
    public async Task<IReadOnlyList<CompanyWithActiveVacancies>> ListAsync(CancellationToken cancellationToken) =>
        await dbContext.Companies
            .AsNoTracking()
            .Where(company => dbContext.Vacancies
                .Any(vacancy => vacancy.CompanyId == company.Id && vacancy.IsActive))
            .OrderBy(company => EF.Functions.Collate(company.Name, "NOCASE"))
            .Select(company => new CompanyWithActiveVacancies(
                company.Name,
                new AddressResponse(
                    company.Address.Street,
                    company.Address.HouseNumber,
                    company.Address.PostalCode,
                    company.Address.City),
                dbContext.Vacancies
                    .Where(vacancy => vacancy.CompanyId == company.Id && vacancy.IsActive)
                    .OrderBy(vacancy => EF.Functions.Collate(vacancy.Title, "NOCASE"))
                    .Select(vacancy => new CompanyWithActiveVacancies.ActiveVacancy(vacancy.Title, vacancy.Description))
                    .ToList()))
            .ToListAsync(cancellationToken);
}
