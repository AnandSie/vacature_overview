using Core.Entities;

namespace Application.Interfaces;

public interface IVacancyApplicationService
{
    Task<Vacancy?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Vacancy> CreateAsync(int companyId, Vacancy vacancy, CancellationToken cancellationToken = default);
    Task<Vacancy?> UpdateAsync(int id, Vacancy vacancy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
