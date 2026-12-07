using Microsoft.AspNetCore.Mvc;
using VacancyOverview.Application.Vacancies;

namespace VacancyOverview.Api.Controllers;

[ApiController]
[Route("vacancies")]
public sealed class VacanciesController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<VacancyResponse>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyList<VacancyResponse>>> List(
        [FromServices] ListVacanciesHandler handler,
        CancellationToken cancellationToken)
    {
        var vacancies = await handler.HandleAsync(cancellationToken);
        return Ok(vacancies);
    }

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

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Update(
        Guid id,
        VacancyRequest request,
        [FromServices] UpdateVacancyHandler handler,
        CancellationToken cancellationToken)
    {
        var found = await handler.HandleAsync(id, request, cancellationToken);
        return found ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromServices] DeleteVacancyHandler handler,
        CancellationToken cancellationToken)
    {
        var found = await handler.HandleAsync(id, cancellationToken);
        return found ? NoContent() : NotFound();
    }
}
