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
}
