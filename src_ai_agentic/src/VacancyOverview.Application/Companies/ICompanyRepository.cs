using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Application.Companies;

public interface ICompanyRepository
{
    void Add(Company company);

    void Remove(Company company);

    Task<Company?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    /// <returns>Every Company, ordered by name.</returns>
    Task<IReadOnlyList<Company>> ListOrderedByNameAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
