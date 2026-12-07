namespace Application.Dtos;

public record CompanyWithVacanciesDto(
    int Id,
    string Name,
    string Address,
    List<VacancySummaryDto> Vacancies
);