using System.ComponentModel.DataAnnotations;
using VacatureOverview.Api.Domain;

namespace VacatureOverview.Api.Contracts;

/// <summary>Body for creating or replacing a company.</summary>
public record CompanyRequest(
    [Required, StringLength(Company.NameMaxLength)] string Name,
    [Required, StringLength(Company.AddressMaxLength)] string Address);

public record CompanyResponse(int Id, string Name, string Address)
{
    public static CompanyResponse From(Company company) => new(company.Id, company.Name, company.Address);
}

/// <summary>A company with its active vacancies, as shown to web users.</summary>
public record CompanyOverviewResponse(int Id, string Name, string Address, IReadOnlyList<VacancyResponse> Vacancies);
