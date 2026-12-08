using Microsoft.EntityFrameworkCore;
using VacancyOverview.Application.ActiveVacancies;
using VacancyOverview.Application.Companies;

namespace VacancyOverview.Infrastructure.Persistence;

internal sealed class CompaniesWithActiveVacanciesReader(VacancyOverviewDbContext dbContext)
    : ICompaniesWithActiveVacanciesReader
{
    // One row per Active Vacancy with its Company, so "Active Vacancy of this Company" is stated once and a
    // Company without one never appears. The rows arrive in display order and are grouped in memory.
    public async Task<IReadOnlyList<CompanyWithActiveVacancies>> ListAsync(CancellationToken cancellationToken)
    {
        var rows = await (
                from vacancy in dbContext.Vacancies.AsNoTracking()
                join company in dbContext.Companies.AsNoTracking()
                    on vacancy.CompanyId equals (Guid?)company.Id
                where vacancy.IsActive
                select new
                {
                    CompanyId = company.Id,
                    company.Name,
                    company.Address.Street,
                    company.Address.HouseNumber,
                    company.Address.PostalCode,
                    company.Address.City,
                    vacancy.Title,
                    vacancy.Description,
                })
            .OrderByIgnoringCase(row => row.Name)
            .ThenBy(row => row.CompanyId)
            .ThenByIgnoringCase(row => row.Title)
            .ToListAsync(cancellationToken);

        // GroupBy keeps the groups, and the rows within each, in the order the query returned them.
        return rows
            .GroupBy(row => row.CompanyId)
            .Select(group =>
            {
                var company = group.First();
                return new CompanyWithActiveVacancies(
                    company.Name,
                    new AddressResponse(company.Street, company.HouseNumber, company.PostalCode, company.City),
                    group.Select(row => new CompanyWithActiveVacancies.ActiveVacancy(row.Title, row.Description)).ToList());
            })
            .ToList();
    }
}
