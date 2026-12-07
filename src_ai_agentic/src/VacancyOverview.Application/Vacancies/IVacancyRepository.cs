using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

public interface IVacancyRepository
{
    void Add(Vacancy vacancy);

    Task<Vacancy?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
