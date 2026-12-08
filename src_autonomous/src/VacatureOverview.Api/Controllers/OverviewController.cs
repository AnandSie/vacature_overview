using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VacatureOverview.Api.Contracts;
using VacatureOverview.Api.Data;

namespace VacatureOverview.Api.Controllers;

/// <summary>Read model for web users (User Story 2).</summary>
[ApiController]
[Route("api/overview")]
public class OverviewController(VacatureDbContext db) : ControllerBase
{
    /// <summary>Companies with at least one active vacancy, each listing only its active vacancies.</summary>
    [HttpGet]
    public async Task<IReadOnlyList<CompanyOverviewResponse>> Get(CancellationToken ct) =>
        await db.Companies.AsNoTracking()
            .Where(c => c.Vacancies.Any(v => v.IsActive))
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Select(c => new CompanyOverviewResponse(
                c.Id,
                c.Name,
                c.Address,
                c.Vacancies
                    .Where(v => v.IsActive)
                    .OrderBy(v => v.Title)
                    .ThenBy(v => v.Id)
                    .Select(v => new VacancyResponse(v.Id, v.Title, v.Description, v.IsActive, v.CompanyId))
                    .ToList()))
            .ToListAsync(ct);
}
