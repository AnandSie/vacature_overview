using VacancyOverview.Application.Companies;

namespace VacancyOverview.Application.ActiveVacancies;

/// <summary>A Company as Visitors see it: its name, its Address and only its Active Vacancies.</summary>
public sealed record CompanyWithActiveVacancies(
    string Name,
    AddressResponse Address,
    IReadOnlyList<CompanyWithActiveVacancies.ActiveVacancy> Vacancies)
{
    public sealed record ActiveVacancy(string Title, string Description);
}
