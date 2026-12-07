using Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi
{
    [Route("api/vacancy")]
    [ApiController]
    public class VacancyController : ControllerBase
    {
        [HttpGet("/{id}")]
        public async Task<IActionResult> GetVacancyById(int id)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateVacancy([FromBody] Vacancy vacancy)
        {
            return Ok();
        }

        [HttpPut("/{id}")]
        public async Task<IActionResult> UpdateVacancy(int id, [FromBody] Vacancy vacancy)
        {
            return Ok();
        }

        [HttpDelete("/{id}")]
        public async Task<IActionResult> DeleteVacancy(int id)
        {
            return Ok();
        }
    }
}
