using System.Globalization;

namespace VacatureOverview.Api.Contracts;

/// <summary>
/// Lists are sorted in memory: SQLite's NOCASE collation only folds ASCII, so "Ölfa" would sort after "Zeta".
/// There is no paging, so every row is loaded anyway.
/// </summary>
internal static class Sorting
{
    private static readonly StringComparer Alphabetical = CreateComparer();

    private static StringComparer CreateComparer()
    {
        try
        {
            return StringComparer.Create(CultureInfo.GetCultureInfo("nl-NL"), CompareOptions.IgnoreCase);
        }
        catch (CultureNotFoundException)
        {
            // Invariant globalization mode (no ICU): fall back rather than fail every list request.
            return StringComparer.OrdinalIgnoreCase;
        }
    }

    public static List<CompanyResponse> SortedByName(this IEnumerable<CompanyResponse> companies) =>
        companies.OrderBy(c => c.Name, Alphabetical).ThenBy(c => c.Id).ToList();

    public static List<VacancyResponse> SortedByTitle(this IEnumerable<VacancyResponse> vacancies) =>
        vacancies.OrderBy(v => v.Title, Alphabetical).ThenBy(v => v.Id).ToList();

    public static List<CompanyOverviewResponse> SortedByName(this IEnumerable<CompanyOverviewResponse> companies) =>
        companies
            .Select(c => c with { Vacancies = c.Vacancies.SortedByTitle() })
            .OrderBy(c => c.Name, Alphabetical)
            .ThenBy(c => c.Id)
            .ToList();
}
