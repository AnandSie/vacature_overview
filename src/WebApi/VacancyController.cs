using Application.Interfaces;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi
{
    [Route("api/vacancy")]
    [ApiController]
    public class VacancyController(IVacancyApplicationService vacancyApplicationService) : ControllerBase
    {
        private readonly IVacancyApplicationService _vacancyApplicationService = vacancyApplicationService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVacancyById(int id, CancellationToken cancellationToken)
        {
            var vacancy = await _vacancyApplicationService.GetByIdAsync(id, cancellationToken);
            return vacancy is null ? NotFound() : Ok(vacancy);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVacancy([FromQuery] int companyId, [FromBody] Vacancy vacancy, CancellationToken cancellationToken)
        {
            try
            {
                var created = await _vacancyApplicationService.CreateAsync(companyId, vacancy, cancellationToken);
                return CreatedAtAction(nameof(GetVacancyById), new { id = created.Id }, created);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVacancy(int id, [FromBody] Vacancy vacancy, CancellationToken cancellationToken)
        {
            var updated = await _vacancyApplicationService.UpdateAsync(id, vacancy, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVacancy(int id, CancellationToken cancellationToken)
        {
            var deleted = await _vacancyApplicationService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
