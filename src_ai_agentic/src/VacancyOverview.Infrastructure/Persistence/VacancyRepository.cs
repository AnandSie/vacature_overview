using Microsoft.EntityFrameworkCore;
using VacancyOverview.Application.Vacancies;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Infrastructure.Persistence;

internal sealed class VacancyRepository(VacancyOverviewDbContext dbContext) : IVacancyRepository
{
    public void Add(Vacancy vacancy) => dbContext.Vacancies.Add(vacancy);

    public void Remove(Vacancy vacancy) => dbContext.Vacancies.Remove(vacancy);

    public Task<Vacancy?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Vacancies.SingleOrDefaultAsync(vacancy => vacancy.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Vacancy>> ListOrderedByTitleAsync(CancellationToken cancellationToken) =>
        await dbContext.Vacancies
            .AsNoTracking()
            .OrderByIgnoringCase(vacancy => vacancy.Title)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
