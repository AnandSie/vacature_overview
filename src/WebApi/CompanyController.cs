using Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi
{
    [Route("api/company")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        
        [HttpGet("companies-with-vacancies")]
        public async Task<IActionResult> GetAllCompaniesWithVacancies()
        {
            return Ok();
        }

        [HttpGet("/{id}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] Company company)
        {
            return Ok();
        }

        [HttpPut("/{id}")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] Company company)
        {
            return Ok();
        }

        [HttpDelete("/{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            return Ok();
        }
    }
}
