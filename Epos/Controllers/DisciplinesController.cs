using Epos.Interfaces;
using Epos.Models.DTO.Discipline;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]

public class DisciplinesController : ControllerBase
{
    private readonly IDisciplineService _service;

    public DisciplinesController(IDisciplineService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DisciplineDto>>> GetAll(CancellationToken ct)
    {
        var disciplines = await _service.GetAllAsync(ct);
        return Ok(disciplines);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DisciplineDto>> GetById(int id, CancellationToken ct)
    {
        var disciplines = await _service.GetAllAsync(ct);
        var discipline = disciplines.FirstOrDefault(d => d.Id == id);

        return discipline != null ? Ok(discipline) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<DisciplineDto>> Create(
        [FromBody] CreateDisciplineRequest request,
        CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DisciplineDto>> Update(
        int id,
        [FromBody] UpdateDisciplineRequest request,
        CancellationToken ct)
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
