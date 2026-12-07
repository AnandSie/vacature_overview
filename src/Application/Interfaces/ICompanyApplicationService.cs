using System;
using Application.Dtos;
using Core.Entities;

namespace Application.Interfaces;

public interface ICompanyApplicationService
{
    Task<List<CompanyWithVacanciesDto>> GetAllWithVacanciesAsync(CancellationToken cancellationToken = default);
    Task<CompanyWithVacanciesDto?> GetWithVacanciesAsync(int id, CancellationToken cancellationToken = default);
    Task<Company?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Company> CreateAsync(Company company, CancellationToken cancellationToken = default);
    Task<Company?> UpdateAsync(int id, Company company, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
