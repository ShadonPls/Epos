using Epos.Interfaces;
using Epos.Models.DTO.Attendances;
using Epos.Models.DTO.Grades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UniJournal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendancesController : ControllerBase
{
    private readonly IAttendanceService _service;

    public AttendancesController(IAttendanceService service)
    {
        _service = service;
    }

    [HttpGet("lesson/{lessonId:int}")]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetByLesson(int lessonId, CancellationToken ct)
    {
        var attendances = await _service.GetByLessonAsync(lessonId, ct);
        return Ok(attendances);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> Create(
        [FromBody] CreateAttendanceRequest request,
        CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return StatusCode(201, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AttendanceDto>> Update(
        int id,
        [FromBody] UpdateAttendanceRequest request,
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
