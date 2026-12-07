using Microsoft.AspNetCore.Mvc;
using VacancyOverview.Application.Companies;

namespace VacancyOverview.Api.Controllers;

[ApiController]
[Route("companies")]
public sealed class CompaniesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CompanyResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<CompanyResponse>> Create(
        CompanyRequest request,
        [FromServices] CreateCompanyHandler handler,
        CancellationToken cancellationToken)
    {
        var company = await handler.HandleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CompanyResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CompanyResponse>> GetById(
        Guid id,
        [FromServices] GetCompanyHandler handler,
        CancellationToken cancellationToken)
    {
        var company = await handler.HandleAsync(id, cancellationToken);
        return company is null ? NotFound() : company;
    }
}
