using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Groups;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services;

public class GroupService : IGroupService
{
    private readonly AppDbContext _dbContext;

    public GroupService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<GroupDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Groups
        .AsNoTracking()
        .Select(g => new
        {
            g.Id,
            g.Name,
            StudentCount = g.Students.Count,
            TeachingLoadCount = g.TeachingLoads.Count
        })
        .OrderBy(g => g.Name)
        .Select(g => new GroupDto(
            g.Id,
            g.Name,
            g.StudentCount,
            g.TeachingLoadCount
        ))
        .ToListAsync(cancellationToken);
    }

    public async Task<GroupDto> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var nameExists = await _dbContext.Groups
            .AnyAsync(g => g.Name == request.Name, cancellationToken);

        if (nameExists)
            throw new InvalidOperationException($"Группа с именем '{request.Name}' уже существует.");

        var group = new Group(request.Name);
        _dbContext.Groups.Add(group);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GroupDto(group.Id, group.Name, 0, 0);
    }

    public async Task<GroupDto> UpdateAsync(int id, UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await _dbContext.Groups
            .Include(g => g.Students)
            .Include(g => g.TeachingLoads)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

        if (group == null)
            throw new KeyNotFoundException($"Группа с ID {id} не найдена.");

        var nameExists = await _dbContext.Groups
            .AnyAsync(g => g.Id != id && g.Name == request.Name, cancellationToken);

        if (nameExists)
            throw new InvalidOperationException($"Группа с именем '{request.Name}' уже существует.");

        group.Rename(request.Name);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GroupDto(
            group.Id,
            group.Name,
            group.Students.Count,
            group.TeachingLoads.Count
        );
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var group = await _dbContext.Groups
            .Include(g => g.Students)
            .Include(g => g.TeachingLoads)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

        if (group == null)
            return;

        if (group.Students.Any() || group.TeachingLoads.Any())
            throw new InvalidOperationException(
                $"Нельзя удалить группу с ID {id}: есть студенты или нагрузка."
            );

        _dbContext.Groups.Remove(group);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
