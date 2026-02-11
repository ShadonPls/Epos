using Epos.Interfaces;
using Epos.Models.DTO.Lesson;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LessonsController : ControllerBase
{
    private readonly ILessonService _service;

    public LessonsController(ILessonService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetAll(CancellationToken ct)
    {
        var lessons = await _service.GetAllAsync(ct);
        return Ok(lessons);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LessonDto>> GetById(int id, CancellationToken ct)
    {
        // Пока делаем так, но лучше добавить отдельный метод в сервис
        var lessons = await _service.GetAllAsync(ct);
        var lesson = lessons.FirstOrDefault(l => l.Id == id);

        return lesson != null ? Ok(lesson) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<LessonDto>> Create(
        [FromBody] CreateLessonRequest request,
        CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<LessonDto>> Update(
        int id,
        [FromBody] UpdateLessonRequest request,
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
