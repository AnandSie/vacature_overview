using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace VacancyOverview.Infrastructure.Persistence;

/// <summary>
/// Orders by text ignoring case, so "acme" sorts with "Acme" instead of after "Zeta".
/// SQLite's NOCASE collation folds ASCII letters only.
/// </summary>
internal static class CaseInsensitiveOrdering
{
    // Must stay a constant: EF only accepts a collation that is known when the query is translated.
    private const string Collation = "NOCASE";

    public static IOrderedQueryable<T> OrderByIgnoringCase<T>(
        this IQueryable<T> source, Expression<Func<T, string>> key) =>
        source.OrderBy(Collated(key));

    public static IOrderedQueryable<T> ThenByIgnoringCase<T>(
        this IOrderedQueryable<T> source, Expression<Func<T, string>> key) =>
        source.ThenBy(Collated(key));

    // Rewrites "x => x.Name" into "x => EF.Functions.Collate(x.Name, "NOCASE")".
    private static Expression<Func<T, string>> Collated<T>(Expression<Func<T, string>> key) =>
        Expression.Lambda<Func<T, string>>(
            Expression.Call(
                typeof(RelationalDbFunctionsExtensions),
                nameof(RelationalDbFunctionsExtensions.Collate),
                [typeof(string)],
                Expression.Property(null, typeof(EF), nameof(EF.Functions)),
                key.Body,
                Expression.Constant(Collation)),
            key.Parameters);
}
