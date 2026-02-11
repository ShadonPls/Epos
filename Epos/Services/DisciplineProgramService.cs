using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.DisciplineProgram;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class DisciplineProgramService : IDisciplineProgramService
    {
        private readonly AppDbContext _dbContext;

        public DisciplineProgramService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<DisciplineProgramDto>> GetAllAsync(CancellationToken ct)
        {
                    return await _dbContext.DisciplinePrograms
            .AsNoTracking()
            .Select(dp => new
            {
                dp.Id,
                dp.DisciplineId,
                DisciplineName = dp.Discipline.Name,
                dp.Theme,
                dp.LessonType,
                dp.Hours
            })
            .OrderBy(x => x.DisciplineId)
            .ThenBy(x => x.Theme)
            .Select(x => new DisciplineProgramDto(
                x.Id,
                x.DisciplineId,
                x.DisciplineName,
                x.Theme,
                x.LessonType,
                x.Hours
            ))
            .ToListAsync(ct);
        }

        public async Task<DisciplineProgramDto> CreateAsync(CreateDisciplineProgramRequest request, CancellationToken ct)
        {
            var discipline = await _dbContext.Disciplines.FindAsync(new object?[] { request.DisciplineId }, ct);
            if (discipline == null)
                throw new KeyNotFoundException($"Дисциплина с ID {request.DisciplineId} не найдена.");

            var program = new DisciplineProgram(discipline, request.Theme, request.LessonType, request.Hours);
            _dbContext.DisciplinePrograms.Add(program);

            await _dbContext.SaveChangesAsync(ct);

            return new DisciplineProgramDto(
                program.Id,
                program.DisciplineId,
                discipline.Name,
                program.Theme,
                program.LessonType,
                program.Hours
            );
        }

        public async Task<DisciplineProgramDto> UpdateAsync(int id, UpdateDisciplineProgramRequest request, CancellationToken ct)
        {
            var program = await _dbContext.DisciplinePrograms
                .Include(dp => dp.Discipline)
                .FirstOrDefaultAsync(dp => dp.Id == id, ct);

            if (program == null)
                throw new KeyNotFoundException($"Программа дисциплины с ID {id} не найдена.");

            program.Update(request.Theme, request.LessonType, request.Hours);

            await _dbContext.SaveChangesAsync(ct);

            return new DisciplineProgramDto(
                program.Id,
                program.DisciplineId,
                program.Discipline.Name,
                program.Theme,
                program.LessonType,
                program.Hours
            );
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var program = await _dbContext.DisciplinePrograms
                .Include(dp => dp.Lessons)
                .FirstOrDefaultAsync(dp => dp.Id == id, ct);

            if (program == null)
                return;

            if (program.Lessons.Any())
                throw new InvalidOperationException(
                    $"Нельзя удалить программу с ID {id}: есть привязанные занятия."
                );

            _dbContext.DisciplinePrograms.Remove(program);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
