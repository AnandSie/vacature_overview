namespace VacancyOverview.Application.Companies;

public sealed class DeleteCompanyHandler(ICompanyRepository companies)
{
    /// <returns><c>false</c> when no Company has the given id.</returns>
    public async Task<bool> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = await companies.GetByIdAsync(id, cancellationToken);
        if (company is null)
        {
            return false;
        }

        companies.Remove(company);
        await companies.SaveChangesAsync(cancellationToken);
        return true;
    }
}
