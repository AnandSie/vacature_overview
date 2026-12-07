using System;
using Core.Entities;

namespace Core.Interfaces;

public interface IVacancyRepository
{
    Task<Vacancy?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Vacancy?> GetByIdWithCompanyAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Vacancy>> GetByCompanyIdAsync(int companyId, CancellationToken cancellationToken = default);
    Task<List<Vacancy>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Vacancy vacancy, CancellationToken cancellationToken = default);
    Task UpdateAsync(Vacancy vacancy, CancellationToken cancellationToken = default);
    Task DeleteAsync(Vacancy vacancy, CancellationToken cancellationToken = default);
}