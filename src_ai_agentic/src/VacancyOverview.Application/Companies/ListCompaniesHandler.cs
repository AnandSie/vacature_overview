namespace VacancyOverview.Application.Companies;

public sealed class ListCompaniesHandler(ICompanyRepository companies)
{
    /// <returns>Every Company ordered by name; empty when none exist.</returns>
    public async Task<IReadOnlyList<CompanyResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var all = await companies.ListOrderedByNameAsync(cancellationToken);
        return all.Select(CompanyResponse.From).ToList();
    }
}
