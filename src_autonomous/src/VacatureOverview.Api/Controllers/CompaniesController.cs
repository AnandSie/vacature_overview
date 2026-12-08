using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VacatureOverview.Api.Contracts;
using VacatureOverview.Api.Data;
using VacatureOverview.Api.Domain;

namespace VacatureOverview.Api.Controllers;

[ApiController]
[Route("api/companies")]
public class CompaniesController(VacatureDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<CompanyResponse>> GetAll(CancellationToken ct) =>
        (await db.Companies.AsNoTracking()
            .Select(c => new CompanyResponse(c.Id, c.Name, c.Address))
            .ToListAsync(ct))
        .SortedByName();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyResponse>> Get(int id, CancellationToken ct)
    {
        var company = await db.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
        return company is null ? NotFound() : CompanyResponse.From(company);
    }

    [HttpPost]
    public async Task<ActionResult<CompanyResponse>> Create(CompanyRequest request, CancellationToken ct)
    {
        var company = new Company { Name = request.Name, Address = request.Address };
        db.Companies.Add(company);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = company.Id }, CompanyResponse.From(company));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CompanyResponse>> Update(int id, CompanyRequest request, CancellationToken ct)
    {
        var company = await db.Companies.FindAsync([id], ct);
        if (company is null)
        {
            return NotFound();
        }

        company.Name = request.Name;
        company.Address = request.Address;

        // Always send the UPDATE, even for an unchanged body, so a concurrent delete is detected.
        db.Entry(company).State = EntityState.Modified;
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound(); // deleted by another request after it was loaded
        }

        return CompanyResponse.From(company);
    }

    /// <summary>Deletes the company together with all of its vacancies.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await db.Companies.Where(c => c.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }

    [HttpGet("{id:int}/vacancies")]
    public async Task<ActionResult<IReadOnlyList<VacancyResponse>>> GetVacancies(int id, CancellationToken ct)
    {
        // One query, so a concurrent delete can't turn a 404 into an empty 200.
        var company = await db.Companies.AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new
            {
                Vacancies = c.Vacancies
                    .Select(v => new VacancyResponse(v.Id, v.Title, v.Description, v.IsActive, v.CompanyId))
                    .ToList(),
            })
            .FirstOrDefaultAsync(ct);

        return company is null ? NotFound() : company.Vacancies.SortedByTitle();
    }

    /// <summary>Creates an active vacancy for the company; only the title is required (User Story 3).</summary>
    [HttpPost("{id:int}/vacancies")]
    public async Task<ActionResult<VacancyResponse>> CreateVacancy(int id, CompanyVacancyRequest request, CancellationToken ct)
    {
        if (!await db.Companies.AnyAsync(c => c.Id == id, ct))
        {
            return NotFound();
        }

        var vacancy = new Vacancy
        {
            Title = request.Title,
            Description = Text.NullIfBlank(request.Description),
            IsActive = true,
            CompanyId = id,
        };
        db.Vacancies.Add(vacancy);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (DbErrors.IsForeignKeyViolation(e))
        {
            return NotFound(); // the company was deleted after the existence check
        }

        return CreatedAtAction(nameof(VacanciesController.Get), "Vacancies", new { id = vacancy.Id }, VacancyResponse.From(vacancy));
    }
}
