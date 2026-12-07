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
        var companies = await _companyRepository.GetAllAsync(cancellationToken);
        var result = new List<CompanyWithVacanciesDto>(companies.Count);

        foreach (var company in companies)
        {
            var companyWithVacancies = await _companyRepository.GetByIdWithVacanciesAsync(company.Id, cancellationToken);
            if (companyWithVacancies is not null)
                result.Add(MapWithVacancies(companyWithVacancies));
        }

        return result;
    }

    public async Task<CompanyWithVacanciesDto?> GetWithVacanciesAsync(int id, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdWithVacanciesAsync(id, cancellationToken);
        return company is null ? null : MapWithVacancies(company);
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

    private static CompanyWithVacanciesDto MapWithVacancies(Company company)
    {
        var vacancies = company.Vacancies
            .Select(vacancy => new VacancySummaryDto(vacancy.Id, vacancy.Title, vacancy.Description))
            .ToList();

        return new CompanyWithVacanciesDto(company.Id, company.Name, company.Address, vacancies);
    }
}
