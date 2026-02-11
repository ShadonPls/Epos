using Epos.Interfaces;
using Epos.Models.DTO.Role;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Epos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;

        public RolesController(IRoleService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetAll(CancellationToken ct)
        {
            var roles = await _service.GetAllAsync(ct);
            return Ok(roles);
        }
    }

}
