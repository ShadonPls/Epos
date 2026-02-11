using Epos.Interfaces;
using Epos.Models.DTO.Grades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly IGradeService _service;

    public GradesController(IGradeService service)
    {
        _service = service;
    }

    [HttpGet("lesson/{lessonId:int}")]
    public async Task<ActionResult<IEnumerable<GradeDto>>> GetByLesson(int lessonId, CancellationToken ct)
    {
        var grades = await _service.GetByLessonAsync(lessonId, ct);
        return Ok(grades);
    }

    [HttpPost]
    public async Task<ActionResult<GradeDto>> Create(
        [FromBody] CreateGradeRequest request,
        CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return StatusCode(201, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GradeDto>> Update(
        int id,
        [FromBody] UpdateGradeRequest request,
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
