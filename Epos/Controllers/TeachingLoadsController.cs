using Epos.Interfaces;
using Epos.Models.DTO.TeachingLoad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachingLoadsController : ControllerBase
{
    private readonly ITeachingLoadService _service;

    public TeachingLoadsController(ITeachingLoadService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeachingLoadDto>>> GetAll(CancellationToken ct)
    {
        var loads = await _service.GetAllAsync(ct);
        return Ok(loads);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeachingLoadDto>> GetById(int id, CancellationToken ct)
    {
        var loads = await _service.GetAllAsync(ct);
        var load = loads.FirstOrDefault(l => l.Id == id);

        return load != null ? Ok(load) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<TeachingLoadDto>> Create(
        [FromBody] CreateTeachingLoadRequest request,
        CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TeachingLoadDto>> Update(
    int id,
    [FromBody] UpdateTeachingLoadRequest request,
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
