namespace VacancyOverview.Application.Companies;

public sealed class UpdateCompanyHandler(ICompanyRepository companies)
{
    /// <summary>Replaces the Company's name and Address with the full new state in the request.</summary>
    /// <returns><c>false</c> when no Company has the given id.</returns>
    public async Task<bool> HandleAsync(Guid id, CompanyRequest request, CancellationToken cancellationToken)
    {
        var company = await companies.GetByIdAsync(id, cancellationToken);
        if (company is null)
        {
            return false;
        }

        company.Update(
            request.Name,
            request.Address?.Street,
            request.Address?.HouseNumber,
            request.Address?.PostalCode,
            request.Address?.City);

        await companies.SaveChangesAsync(cancellationToken);
        return true;
    }
}
