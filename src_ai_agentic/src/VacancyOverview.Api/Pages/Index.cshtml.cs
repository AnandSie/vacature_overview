using Microsoft.AspNetCore.Mvc.RazorPages;
using VacancyOverview.Application.ActiveVacancies;

namespace VacancyOverview.Api.Pages;

/// <summary>The Visitor page: every Company with its Active Vacancies (ADR 0004).</summary>
public sealed class IndexModel(ListCompaniesWithActiveVacanciesHandler handler) : PageModel
{
    public IReadOnlyList<CompanyWithActiveVacancies> Companies { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Companies = await handler.HandleAsync(cancellationToken);
    }

    /// <summary>
    /// Splits a description at every line break (<c>\r\n</c>, a lone <c>\r</c> or <c>\n</c>), so the view can
    /// show each line as encoded text with a <c>&lt;br&gt;</c> between them.
    /// </summary>
    public static IReadOnlyList<string> LinesOf(string description) =>
        description.Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
}
