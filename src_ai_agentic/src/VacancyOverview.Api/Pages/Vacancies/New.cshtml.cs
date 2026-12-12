using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VacancyOverview.Application.Companies;
using VacancyOverview.Application.Vacancies;
using VacancyOverview.Domain;

namespace VacancyOverview.Api.Pages.Vacancies;

/// <summary>
/// The form on which a Visitor creates a Vacancy for an existing Company (ADR 0004). The form fields carry the
/// API field names (<c>title</c>, <c>description</c>, <c>companyId</c>), the same keys the domain reports errors
/// under. Razor Pages checks the anti-forgery token on every POST.
/// </summary>
public sealed class NewVacancyModel(ListCompaniesHandler listCompanies, CreateVisitorVacancyHandler createVacancy)
    : PageModel
{
    /// <summary>Every Company a Visitor can choose, ordered by name ignoring case.</summary>
    public IReadOnlyList<CompanyResponse> Companies { get; private set; } = [];

    [BindProperty(Name = "title")]
    public string? Title { get; set; }

    [BindProperty(Name = "description")]
    public string? Description { get; set; }

    // A value that is not a GUID binds as null, which the domain reports as a missing Company.
    [BindProperty(Name = "companyId")]
    public Guid? CompanyId { get; set; }

    /// <summary>
    /// Set by a successful submit and kept in TempData across its redirect, so the confirmation shows once and a
    /// refresh neither shows it again nor submits again.
    /// </summary>
    [TempData]
    public bool Created { get; set; }

    /// <summary>
    /// The messages of a rejected submit, keyed by form field name. They come from the domain and
    /// <c>LinkedCompany</c> as they are, so no rule is repeated here (ADR 0003).
    /// </summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; private set; } = new Dictionary<string, string[]>();

    /// <summary>Whether this page shows a rejected submit, which keeps the entered values and shows its errors.</summary>
    public bool Rejected => Errors.Count > 0;

    /// <summary>The messages for <paramref name="field"/>, or none when it is valid.</summary>
    public IReadOnlyList<string> ErrorsFor(string field) =>
        Errors.TryGetValue(field, out var messages) ? messages : [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Companies = await listCompanies.HandleAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        try
        {
            await createVacancy.HandleAsync(new VisitorVacancyRequest(Title, Description, CompanyId), cancellationToken);
        }
        catch (DomainValidationException exception)
        {
            Errors = exception.Errors;
            Companies = await listCompanies.HandleAsync(cancellationToken);
            return Page();
        }

        Created = true;
        return RedirectToPage();
    }
}
