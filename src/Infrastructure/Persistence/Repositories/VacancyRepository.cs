using System;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class VacancyRepository:IVacancyRepository
{
    private readonly AppDbContext _dbContext;

    public VacancyRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Vacancy?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Vacancies
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<Vacancy?> GetByIdWithCompanyAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Vacancies
            .Include(v => v.Company)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<List<Vacancy>> GetByCompanyIdAsync(int companyId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Vacancies
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Vacancy>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Vacancies
            .AsNoTracking()
            .Include(v => v.Company)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        await _dbContext.Vacancies.AddAsync(vacancy, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        _dbContext.Vacancies.Update(vacancy);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Vacancy vacancy, CancellationToken cancellationToken = default)
    {
        _dbContext.Vacancies.Remove(vacancy);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
