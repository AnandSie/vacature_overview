using System;
using Application.Interfaces;
using Core.Entities;
using Core.Interfaces;

namespace Application.Usecases;

public class VacancyApplicationService(
    IVacancyRepository vacancyRepository,
    ICompanyRepository companyRepository) : IVacancyApplicationService
{
    private readonly IVacancyRepository _vacancyRepository = vacancyRepository;
    private readonly ICompanyRepository _companyRepository = companyRepository;

    public Task<Vacancy?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _vacancyRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Vacancy> CreateAsync(int companyId, Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(companyId, cancellationToken)
            ?? throw new KeyNotFoundException($"Company with id {companyId} was not found.");

        vacancy.AssignToCompany(company);
        await _vacancyRepository.AddAsync(vacancy, cancellationToken);
        return vacancy;
    }

    public async Task<Vacancy?> UpdateAsync(int id, Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        var existing = await _vacancyRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return null;

        existing.Update(vacancy.Title, vacancy.Description);
        await _vacancyRepository.UpdateAsync(existing, cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var vacancy = await _vacancyRepository.GetByIdAsync(id, cancellationToken);
        if (vacancy is null)
            return false;

        await _vacancyRepository.DeleteAsync(vacancy, cancellationToken);
        return true;
    }
}
