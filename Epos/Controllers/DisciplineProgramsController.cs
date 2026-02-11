using Epos.Interfaces;
using Epos.Models.DTO.DisciplineProgram;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplineProgramsController : ControllerBase
{
    private readonly IDisciplineProgramService _service;

    public DisciplineProgramsController(IDisciplineProgramService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DisciplineProgramDto>>> GetAll(CancellationToken ct)
    {
        var programs = await _service.GetAllAsync(ct);
        return Ok(programs);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DisciplineProgramDto>> GetById(int id, CancellationToken ct)
    {
        var programs = await _service.GetAllAsync(ct);
        var program = programs.FirstOrDefault(p => p.Id == id);

        return program != null ? Ok(program) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<DisciplineProgramDto>> Create(
        [FromBody] CreateDisciplineProgramRequest request,
        CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DisciplineProgramDto>> Update(
        int id,
        [FromBody] UpdateDisciplineProgramRequest request,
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
