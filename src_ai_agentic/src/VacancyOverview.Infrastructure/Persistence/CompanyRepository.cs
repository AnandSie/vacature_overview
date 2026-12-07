using Microsoft.EntityFrameworkCore;
using VacancyOverview.Application.Companies;
using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Infrastructure.Persistence;

internal sealed class CompanyRepository(VacancyOverviewDbContext dbContext) : ICompanyRepository
{
    public void Add(Company company) => dbContext.Companies.Add(company);

    public void Remove(Company company) => dbContext.Companies.Remove(company);

    public Task<Company?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Companies.SingleOrDefaultAsync(company => company.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Companies.AnyAsync(company => company.Id == id, cancellationToken);

    // NOCASE makes "acme" sort with "Acme" instead of after "Zeta"; SQLite folds ASCII letters only.
    public async Task<IReadOnlyList<Company>> ListOrderedByNameAsync(CancellationToken cancellationToken) =>
        await dbContext.Companies
            .AsNoTracking()
            .OrderBy(company => EF.Functions.Collate(company.Name, "NOCASE"))
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
