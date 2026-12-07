using VacancyOverview.Application.Companies;
using VacancyOverview.Domain;

namespace VacancyOverview.Application.Vacancies;

/// <summary>
/// Guards that a Vacancy is only ever linked to a Company that exists. The domain cannot check
/// this itself, because Vacancy refers to its Company by id only.
/// </summary>
internal static class LinkedCompany
{
    public const string Field = "companyId";

    /// <summary>
    /// Checks that <paramref name="companyId"/> is <c>null</c> or names an existing Company,
    /// alongside applying a domain change to a Vacancy. An unknown Company is reported under
    /// <c>companyId</c> in one <see cref="DomainValidationException"/>, together with any field
    /// errors the domain change reports itself.
    /// </summary>
    /// <returns>What the domain change returns, such as a newly created Vacancy.</returns>
    public static async Task<T> CheckExistsAlongsideAsync<T>(
        ICompanyRepository companies,
        Guid? companyId,
        Func<T> domainChange,
        CancellationToken cancellationToken)
    {
        var companyIsUnknown = companyId is { } id && !await companies.ExistsAsync(id, cancellationToken);

        T result;
        try
        {
            result = domainChange();
        }
        catch (DomainValidationException exception) when (companyIsUnknown)
        {
            throw UnknownCompany(exception.Errors);
        }

        if (companyIsUnknown)
        {
            throw UnknownCompany(new Dictionary<string, string[]>());
        }

        return result;
    }

    /// <inheritdoc cref="CheckExistsAlongsideAsync{T}"/>
    public static Task CheckExistsAlongsideAsync(
        ICompanyRepository companies,
        Guid? companyId,
        Action domainChange,
        CancellationToken cancellationToken) =>
        CheckExistsAlongsideAsync(
            companies,
            companyId,
            () =>
            {
                domainChange();
                return true;
            },
            cancellationToken);

    private static DomainValidationException UnknownCompany(IReadOnlyDictionary<string, string[]> otherErrors)
    {
        var errors = new Dictionary<string, string[]>(otherErrors, StringComparer.Ordinal)
        {
            [Field] = ["No Company exists with the given companyId."],
        };
        return new DomainValidationException(errors);
    }
}
