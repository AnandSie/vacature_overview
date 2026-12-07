using System;
using Core.Entities;

namespace Core.Interfaces;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Company?> GetByIdWithVacanciesAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Company>> GetCompaniesWithVacanciesAsync(CancellationToken cancellationToken = default);
    Task<List<Company>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Company company, CancellationToken cancellationToken = default);
    Task UpdateAsync(Company company, CancellationToken cancellationToken = default);
    Task DeleteAsync(Company company, CancellationToken cancellationToken = default);
}
