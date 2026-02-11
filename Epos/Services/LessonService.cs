using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Lesson;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class LessonService : ILessonService
    {
        private readonly AppDbContext _dbContext;

        public LessonService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<LessonDto>> GetAllAsync(CancellationToken ct)
        {
                    return await _dbContext.Lessons
            .Include(l => l.TeachingLoad)
                .ThenInclude(tl => tl.Discipline)
            .Include(l => l.TeachingLoad)
                .ThenInclude(tl => tl.Group)
            .AsNoTracking()
            .Select(l => new
            {
                l.Id,
                l.TeachingLoadId,
                DisciplineName = l.TeachingLoad.Discipline.Name,
                GroupName = l.TeachingLoad.Group.Name,
                l.Date,
                l.LessonNumber,
                GradeCount = l.Grades.Count,
                AttendanceCount = l.Attendances.Count
            })
            .OrderBy(l => l.Date)
            .Select(l => new LessonDto(
                l.Id,
                l.TeachingLoadId,
                l.DisciplineName,
                l.GroupName,
                l.Date,
                l.LessonNumber,
                l.GradeCount,
                l.AttendanceCount
            ))
            .ToListAsync(ct);
        }

        public async Task<LessonDto> CreateAsync(CreateLessonRequest request, CancellationToken ct)
        {
            var teachingLoad = await _dbContext.TeachingLoads.FindAsync(new object?[] { request.TeachingLoadId }, ct);
            if (teachingLoad == null)
                throw new KeyNotFoundException($"Нагрузка с ID {request.TeachingLoadId} не найдена.");

            DisciplineProgram? program = null;
            if (request.DisciplineProgramId.HasValue)
            {
                program = await _dbContext.DisciplinePrograms.FindAsync(new object?[] { request.DisciplineProgramId.Value }, ct);
                if (program == null)
                    throw new KeyNotFoundException($"Программа с ID {request.DisciplineProgramId} не найдена.");
            }

            var lesson = new Lesson(teachingLoad, request.Date, request.LessonNumber, program);
            _dbContext.Lessons.Add(lesson);

            await _dbContext.SaveChangesAsync(ct);

            return new LessonDto(
                lesson.Id,
                lesson.TeachingLoadId,
                teachingLoad.Discipline.Name,
                teachingLoad.Group.Name,
                lesson.Date,
                lesson.LessonNumber,
                0,
                0
            );
        }

        public async Task<LessonDto> UpdateAsync(int id, UpdateLessonRequest request, CancellationToken ct)
        {
            var lesson = await _dbContext.Lessons
                .Include(l => l.TeachingLoad)
                    .ThenInclude(tl => tl.Discipline)
                .Include(l => l.TeachingLoad)
                    .ThenInclude(tl => tl.Group)
                .Include(l => l.Grades)
                .Include(l => l.Attendances)
                .FirstOrDefaultAsync(l => l.Id == id, ct);

            if (lesson == null)
                throw new KeyNotFoundException($"Занятие с ID {id} не найдено.");

            if (lesson.Grades.Any() || lesson.Attendances.Any())
                throw new InvalidOperationException("Нельзя изменить занятие с оценками или пропусками.");

            // 1. Обновляем основные поля через метод домена
            lesson.Update(request.Date, request.LessonNumber);

            // 2. Обновляем программу через метод домена
            if (request.DisciplineProgramId.HasValue)
            {
                var program = await _dbContext.DisciplinePrograms.FindAsync(
                    new object?[] { request.DisciplineProgramId.Value }, ct);

                if (program == null)
                    throw new KeyNotFoundException($"Программа с ID {request.DisciplineProgramId} не найдена.");

                // Используем метод SetProgram!
                lesson.SetProgram(program);
            }
            else
            {
                // Используем метод SetProgram!
                lesson.SetProgram(null);
            }

            await _dbContext.SaveChangesAsync(ct);

            return new LessonDto(
                lesson.Id,
                lesson.TeachingLoadId,
                lesson.TeachingLoad.Discipline.Name,
                lesson.TeachingLoad.Group.Name,
                lesson.Date,
                lesson.LessonNumber,
                lesson.Grades.Count,
                lesson.Attendances.Count
            );
        }



        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var lesson = await _dbContext.Lessons
                .Include(l => l.Grades)
                .Include(l => l.Attendances)
                .FirstOrDefaultAsync(l => l.Id == id, ct);

            if (lesson == null)
                return;

            if (lesson.Grades.Any() || lesson.Attendances.Any())
                throw new InvalidOperationException("Нельзя удалить занятие с оценками или пропусками.");

            _dbContext.Lessons.Remove(lesson);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
