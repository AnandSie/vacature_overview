using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Application.Vacancies;

public sealed class CreateVacancyHandler(IVacancyRepository vacancies)
{
    public async Task<VacancyResponse> HandleAsync(VacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = Vacancy.Create(request.Title, request.Description);

        vacancies.Add(vacancy);
        await vacancies.SaveChangesAsync(cancellationToken);

        return VacancyResponse.From(vacancy);
    }
}
