using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Application.Companies;

// Request DTOs are deliberately nullable and carry no data annotations:
// every rule lives in the domain (ADR 0003).

/// <summary>The full state of a Company as sent by the client, for both create and update.</summary>
public sealed record CompanyRequest(string? Name, AddressRequest? Address);

public sealed record AddressRequest(string? Street, string? HouseNumber, string? PostalCode, string? City);

public sealed record CompanyResponse(Guid Id, string Name, AddressResponse Address)
{
    public static CompanyResponse From(Company company) => new(
        company.Id,
        company.Name,
        new AddressResponse(
            company.Address.Street,
            company.Address.HouseNumber,
            company.Address.PostalCode,
            company.Address.City));
}

public sealed record AddressResponse(string Street, string HouseNumber, string PostalCode, string City);
