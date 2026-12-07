using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Application.Companies;

public interface ICompanyRepository
{
    void Add(Company company);

    Task<Company?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
