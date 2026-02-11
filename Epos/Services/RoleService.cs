using Epos.Data;
using Epos.Interfaces;
using Epos.Models.DTO.Role;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _dbContext;

        public RoleService(AppDbContext dbContext) => _dbContext = dbContext;

        public async Task<IReadOnlyCollection<RoleDto>> GetAllAsync(CancellationToken ct)
        {
            return await _dbContext.Roles
                .AsNoTracking()
                .Select(r => new RoleDto(r.Id, r.Name))
                .ToListAsync(ct);
        }
    }
}
