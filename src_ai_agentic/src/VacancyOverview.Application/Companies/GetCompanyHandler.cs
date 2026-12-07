namespace VacancyOverview.Application.Companies;

public sealed class GetCompanyHandler(ICompanyRepository companies)
{
    /// <returns>The Company, or <c>null</c> when no Company has the given id.</returns>
    public async Task<CompanyResponse?> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = await companies.GetByIdAsync(id, cancellationToken);
        return company is null ? null : CompanyResponse.From(company);
    }
}
