using Microsoft.AspNetCore.Mvc;
using VacancyOverview.Application.Companies;

namespace VacancyOverview.Api.Controllers;

[ApiController]
[Route("companies")]
[Produces("application/json")]
public sealed class CompaniesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CompanyResponse>(StatusCodes.Status201Created)]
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
    [ProducesResponseType<CompanyResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<ActionResult<CompanyResponse>> GetById(Guid id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
