using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

public interface IVacancyRepository
{
    void Add(Vacancy vacancy);

    void Remove(Vacancy vacancy);

    Task<Vacancy?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <returns>Every Vacancy, ordered by title.</returns>
    Task<IReadOnlyList<Vacancy>> ListOrderedByTitleAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
