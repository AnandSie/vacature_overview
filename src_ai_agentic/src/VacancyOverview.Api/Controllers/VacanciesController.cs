using Microsoft.AspNetCore.Mvc;
using VacancyOverview.Application.Vacancies;

namespace VacancyOverview.Api.Controllers;

[ApiController]
[Route("vacancies")]
public sealed class VacanciesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<VacancyResponse>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<VacancyResponse>> Create(
        VacancyRequest request,
        [FromServices] CreateVacancyHandler handler,
        CancellationToken cancellationToken)
    {
        var vacancy = await handler.HandleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = vacancy.Id }, vacancy);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<VacancyResponse>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<VacancyResponse>> GetById(
        Guid id,
        [FromServices] GetVacancyHandler handler,
        CancellationToken cancellationToken)
    {
        var vacancy = await handler.HandleAsync(id, cancellationToken);
        return vacancy is null ? NotFound() : vacancy;
    }
}
