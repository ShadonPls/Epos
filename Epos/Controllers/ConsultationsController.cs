using Epos.Interfaces;
using Epos.Models.DTO.Consultation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultationsController : ControllerBase
    {
        private readonly IConsultationService _service;

        public ConsultationsController(IConsultationService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConsultationDto>>> GetAll(CancellationToken ct)
        {
            var consultations = await _service.GetAllAsync(ct);
            return Ok(consultations);
        }

        [HttpPost]
        public async Task<ActionResult<ConsultationDto>> Create([FromBody] CreateConsultationRequest request, CancellationToken ct)
        {
            var created = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetAll), created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ConsultationDto>> Update(int id, [FromBody] UpdateConsultationRequest request, CancellationToken ct)
        {
            var updated = await _service.UpdateAsync(id, request, ct);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }

}
