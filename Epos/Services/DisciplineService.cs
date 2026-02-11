using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Discipline;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class DisciplineService : IDisciplineService
    {
        private readonly AppDbContext _dbContext;

        public DisciplineService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<DisciplineDto>> GetAllAsync(CancellationToken ct)
        {
                    return await _dbContext.Disciplines
            .AsNoTracking()
            .Select(d => new
            {
                d.Id,
                d.Name,
                DisciplineProgramCount = d.DisciplinePrograms.Count(),
                TeachingLoadCount = d.TeachingLoads.Count()
            })
            .OrderBy(x => x.Name)
            .Select(x => new DisciplineDto(
                x.Id,
                x.Name,
                x.DisciplineProgramCount,
                x.TeachingLoadCount
            ))
            .ToListAsync(ct);
        }

        public async Task<DisciplineDto> CreateAsync(CreateDisciplineRequest request, CancellationToken ct)
        {
            var nameExists = await _dbContext.Disciplines
                .AnyAsync(d => d.Name == request.Name, ct);

            if (nameExists)
                throw new InvalidOperationException($"Дисциплина '{request.Name}' уже существует.");

            var discipline = new Discipline(request.Name);
            _dbContext.Disciplines.Add(discipline);

            await _dbContext.SaveChangesAsync(ct);

            return new DisciplineDto(discipline.Id, discipline.Name, 0, 0);
        }

        public async Task<DisciplineDto> UpdateAsync(int id, UpdateDisciplineRequest request, CancellationToken ct)
        {
            var discipline = await _dbContext.Disciplines
                .Include(d => d.DisciplinePrograms)
                .Include(d => d.TeachingLoads)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (discipline == null)
                throw new KeyNotFoundException($"Дисциплина с ID {id} не найдена.");

            var nameExists = await _dbContext.Disciplines
                .AnyAsync(d => d.Id != id && d.Name == request.Name, ct);

            if (nameExists)
                throw new InvalidOperationException($"Дисциплина '{request.Name}' уже существует.");

            discipline.Rename(request.Name);
            await _dbContext.SaveChangesAsync(ct);

            return new DisciplineDto(
                discipline.Id,
                discipline.Name,
                discipline.DisciplinePrograms.Count,
                discipline.TeachingLoads.Count
            );
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var discipline = await _dbContext.Disciplines
                .Include(d => d.DisciplinePrograms)
                .Include(d => d.TeachingLoads)
                .FirstOrDefaultAsync(d => d.Id == id, ct);

            if (discipline == null)
                return;

            if (discipline.DisciplinePrograms.Any() || discipline.TeachingLoads.Any())
                throw new InvalidOperationException(
                    $"Нельзя удалить дисциплину с ID {id}: есть программа или нагрузка."
                );

            _dbContext.Disciplines.Remove(discipline);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
