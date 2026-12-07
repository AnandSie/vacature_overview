using System;
using Application.Dtos;
using Application.Interfaces;
using Core.Entities;
using Core.Interfaces;

namespace Application.Usecases;

public class CompanyApplicationService(ICompanyRepository companyRepository) : ICompanyApplicationService
{
    private readonly ICompanyRepository _companyRepository = companyRepository;


    public async Task<List<CompanyWithVacanciesDto>> GetAllWithVacanciesAsync(CancellationToken cancellationToken = default)
    {
        var companies = await _companyRepository.GetCompaniesWithVacanciesAsync(cancellationToken);

        var result = companies
            .Select(c => new CompanyWithVacanciesDto(
                    c.Id,
                    c.Name,
                    c.Address,
                    c.Vacancies.Select(v => new VacancySummaryDto(v.Id, v.Title, v.Description))
                .ToList()
        ))
        .ToList();

        return result;
    }

    
    public async Task<CompanyWithVacanciesDto?> GetWithVacanciesAsync(int id, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdWithVacanciesAsync(id, cancellationToken);
        if (company is null)
        {
            return null;
        }

        var vacancies = company.Vacancies
            .Select(vacancy => new VacancySummaryDto(vacancy.Id, vacancy.Title, vacancy.Description))
            .ToList();
        
        return company is null ? null : new CompanyWithVacanciesDto(company.Id, company.Name, company.Address, vacancies);
    }

    public Task<Company?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _companyRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Company> CreateAsync(Company company, CancellationToken cancellationToken = default)
    {
        await _companyRepository.AddAsync(company, cancellationToken);
        return company;
    }

    public async Task<Company?> UpdateAsync(int id, Company company, CancellationToken cancellationToken = default)
    {
        var existing = await _companyRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return null;

        existing.Update(company.Name, company.Address);
        await _companyRepository.UpdateAsync(existing, cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(id, cancellationToken);
        if (company is null)
            return false;

        await _companyRepository.DeleteAsync(company, cancellationToken);
        return true;
    }
}
