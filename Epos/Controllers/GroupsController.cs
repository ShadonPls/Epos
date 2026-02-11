using Epos.Interfaces;
using Epos.Models.DTO.Groups;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;

    public GroupsController(IGroupService groupService)
    {
        _groupService = groupService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupDto>>> GetAll(CancellationToken cancellationToken)
    {
        var groups = await _groupService.GetAllAsync(cancellationToken);
        return Ok(groups);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GroupDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var groups = await _groupService.GetAllAsync(cancellationToken);
        var group = groups.FirstOrDefault(g => g.Id == id);

        return group != null ? Ok(group) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<GroupDto>> Create(
        [FromBody] CreateGroupRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _groupService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GroupDto>> Update(
        int id,
        [FromBody] UpdateGroupRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _groupService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _groupService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
