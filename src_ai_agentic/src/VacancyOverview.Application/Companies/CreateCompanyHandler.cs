using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Application.Companies;

public sealed class CreateCompanyHandler(ICompanyRepository companies)
{
    public async Task<CompanyResponse> HandleAsync(CompanyRequest request, CancellationToken cancellationToken)
    {
        var company = Company.Create(
            request.Name,
            request.Address?.Street,
            request.Address?.HouseNumber,
            request.Address?.PostalCode,
            request.Address?.City);

        companies.Add(company);
        await companies.SaveChangesAsync(cancellationToken);

        return CompanyResponse.From(company);
    }
}
