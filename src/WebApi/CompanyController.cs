using Application.Interfaces;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi
{
    [Route("api/company")]
    [ApiController]
    public class CompanyController(ICompanyApplicationService companyApplicationService) : ControllerBase
    {
        private readonly ICompanyApplicationService _companyApplicationService = companyApplicationService;

        [HttpGet("companies-with-vacancies")]
        public async Task<IActionResult> GetAllCompaniesWithVacancies(CancellationToken cancellationToken)
        {
            var companies = await _companyApplicationService.GetAllWithVacanciesAsync(cancellationToken);
            return Ok(companies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(int id, CancellationToken cancellationToken)
        {
            var company = await _companyApplicationService.GetByIdAsync(id, cancellationToken);
            return company is null ? NotFound() : Ok(company);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] Company company, CancellationToken cancellationToken)
        {
            var created = await _companyApplicationService.CreateAsync(company, cancellationToken);
            return CreatedAtAction(nameof(GetCompanyById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] Company company, CancellationToken cancellationToken)
        {
            var updated = await _companyApplicationService.UpdateAsync(id, company, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id, CancellationToken cancellationToken)
        {
            var deleted = await _companyApplicationService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
