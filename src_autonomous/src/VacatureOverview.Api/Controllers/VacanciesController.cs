using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VacatureOverview.Api.Contracts;
using VacatureOverview.Api.Data;
using VacatureOverview.Api.Domain;

namespace VacatureOverview.Api.Controllers;

[ApiController]
[Route("api/vacancies")]
public class VacanciesController(VacatureDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<VacancyResponse>> GetAll(CancellationToken ct) =>
        (await db.Vacancies.AsNoTracking()
            .Select(v => new VacancyResponse(v.Id, v.Title, v.Description, v.IsActive, v.CompanyId))
            .ToListAsync(ct))
        .SortedByTitle();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VacancyResponse>> Get(int id, CancellationToken ct)
    {
        var vacancy = await db.Vacancies.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id, ct);
        return vacancy is null ? NotFound() : VacancyResponse.From(vacancy);
    }

    [HttpPost]
    public async Task<ActionResult<VacancyResponse>> Create(VacancyRequest request, CancellationToken ct)
    {
        if (!await db.Companies.AnyAsync(c => c.Id == request.CompanyId, ct))
        {
            return UnknownCompany();
        }

        var vacancy = new Vacancy
        {
            Title = request.Title,
            Description = Text.NullIfBlank(request.Description),
            IsActive = request.IsActive,
            CompanyId = request.CompanyId,
        };
        db.Vacancies.Add(vacancy);
        if (!await TrySave(ct))
        {
            return UnknownCompany();
        }

        return CreatedAtAction(nameof(Get), new { id = vacancy.Id }, VacancyResponse.From(vacancy));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<VacancyResponse>> Update(int id, VacancyRequest request, CancellationToken ct)
    {
        var vacancy = await db.Vacancies.FindAsync([id], ct);
        if (vacancy is null)
        {
            return NotFound();
        }

        if (vacancy.CompanyId != request.CompanyId
            && !await db.Companies.AnyAsync(c => c.Id == request.CompanyId, ct))
        {
            return UnknownCompany();
        }

        vacancy.Title = request.Title;
        vacancy.Description = Text.NullIfBlank(request.Description);
        vacancy.IsActive = request.IsActive;
        vacancy.CompanyId = request.CompanyId;

        // Always send the UPDATE, even for an unchanged body, so a concurrent delete is detected.
        db.Entry(vacancy).State = EntityState.Modified;
        try
        {
            if (!await TrySave(ct))
            {
                return UnknownCompany();
            }
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound(); // deleted by another request after it was loaded
        }

        return VacancyResponse.From(vacancy);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await db.Vacancies.Where(v => v.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }

    /// <summary>Saves; false when the company was deleted after the existence check.</summary>
    private async Task<bool> TrySave(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException e) when (DbErrors.IsForeignKeyViolation(e))
        {
            return false;
        }
    }

    private ActionResult UnknownCompany()
    {
        ModelState.AddModelError(nameof(VacancyRequest.CompanyId), "Company does not exist.");
        return ValidationProblem(ModelState);
    }
}
