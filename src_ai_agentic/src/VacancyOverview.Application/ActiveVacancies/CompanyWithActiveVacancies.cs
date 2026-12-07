namespace VacancyOverview.Application.ActiveVacancies;

/// <summary>A Company as Visitors see it: its name, its Address and only its Active Vacancies.</summary>
public sealed record CompanyWithActiveVacancies(
    string Name,
    CompanyWithActiveVacancies.CompanyAddress Address,
    IReadOnlyList<CompanyWithActiveVacancies.ActiveVacancy> Vacancies)
{
    public sealed record CompanyAddress(string Street, string HouseNumber, string PostalCode, string City);

    public sealed record ActiveVacancy(string Title, string Description);
}
