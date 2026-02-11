using Epos.Interfaces;
using Epos.Models.DTO.Teacher;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _service;

    public TeachersController(ITeacherService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeacherDto>>> GetAll(CancellationToken ct)
    {
        var teachers = await _service.GetAllAsync(ct);
        return Ok(teachers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeacherDto>> GetById(int id, CancellationToken ct)
    {
        var teachers = await _service.GetAllAsync(ct);
        var teacher = teachers.FirstOrDefault(t => t.Id == id);
        return teacher != null ? Ok(teacher) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<TeacherDto>> Create([FromBody] CreateTeacherRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TeacherDto>> Update(int id, [FromBody] UpdateTeacherRequest request, CancellationToken ct)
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
