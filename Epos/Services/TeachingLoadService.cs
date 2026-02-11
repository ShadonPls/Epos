using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.TeachingLoad;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class TeachingLoadService : ITeachingLoadService
    {
        private readonly AppDbContext _dbContext;

        public TeachingLoadService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<TeachingLoadDto>> GetAllAsync(CancellationToken ct)
        {
                    return await _dbContext.TeachingLoads
            .Include(tl => tl.Teacher)
            .Include(tl => tl.Group)
            .Include(tl => tl.Discipline)
            .AsNoTracking()
            .Select(tl => new
            {
                tl.Id,
                tl.TeacherId,
                TeacherFirstName = tl.Teacher.FirstName,
                TeacherLastName = tl.Teacher.LastName,
                TeacherMiddleName = tl.Teacher.MiddleName,
                tl.GroupId,
                GroupName = tl.Group.Name,
                tl.DisciplineId,
                DisciplineName = tl.Discipline.Name,
                TotalHours = tl.LectureHours + tl.PracticeHours + tl.ConsultationHours +
                             tl.CourseworkHours + tl.ExamHours
            })
            .OrderBy(x => x.GroupName)
            .ThenBy(x => x.DisciplineName)
            .Select(x => new TeachingLoadDto(
                x.Id,
                x.TeacherId,
                $"{x.TeacherLastName} {x.TeacherFirstName} {x.TeacherMiddleName}".Trim(),
                x.GroupId,
                x.GroupName,
                x.DisciplineId,
                x.DisciplineName,
                x.TotalHours
            ))
            .ToListAsync(ct);
        }

        public async Task<TeachingLoadDto> CreateAsync(CreateTeachingLoadRequest request, CancellationToken ct)
        {
            var teacher = await _dbContext.Teachers.FindAsync(new object?[] { request.TeacherId }, ct);
            var group = await _dbContext.Groups.FindAsync(new object?[] { request.GroupId }, ct);
            var discipline = await _dbContext.Disciplines.FindAsync(new object?[] { request.DisciplineId }, ct);

            if (teacher == null || group == null || discipline == null)
                throw new KeyNotFoundException("Не найдены учитель, группа или дисциплина.");

            var load = new TeachingLoad(
                teacher, group, discipline,
                request.LectureHours, request.PracticeHours,
                request.ConsultationHours, request.CourseworkHours, request.ExamHours
            );

            _dbContext.TeachingLoads.Add(load);
            await _dbContext.SaveChangesAsync(ct);

            return new TeachingLoadDto(
                load.Id, teacher.Id, teacher.GetFullName(),
                group.Id, group.Name, discipline.Id, discipline.Name,
                load.LectureHours + load.PracticeHours + load.ConsultationHours +
                load.CourseworkHours + load.ExamHours
            );
        }


        // Реализация
        public async Task<TeachingLoadDto> UpdateAsync(int id, UpdateTeachingLoadRequest request, CancellationToken ct)
        {
            var load = await _dbContext.TeachingLoads
                .Include(tl => tl.Teacher)
                .Include(tl => tl.Group)
                .Include(tl => tl.Discipline)
                .FirstOrDefaultAsync(tl => tl.Id == id, ct);

            if (load == null)
                throw new KeyNotFoundException($"Нагрузка с ID {id} не найдена.");

            load.UpdateHours(
                request.LectureHours,
                request.PracticeHours,
                request.ConsultationHours,
                request.CourseworkHours,
                request.ExamHours
            );

            await _dbContext.SaveChangesAsync(ct);

            return new TeachingLoadDto(
                load.Id,
                load.TeacherId,
                load.Teacher.GetFullName(),
                load.GroupId,
                load.Group.Name,
                load.DisciplineId,
                load.Discipline.Name,
                load.LectureHours + load.PracticeHours + load.ConsultationHours +
                load.CourseworkHours + load.ExamHours
            );
        }


        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var load = await _dbContext.TeachingLoads
                .Include(tl => tl.Lessons)
                .FirstOrDefaultAsync(tl => tl.Id == id, ct);

            if (load == null)
                return;

            if (load.Lessons.Any())
                throw new InvalidOperationException("Нельзя удалить нагрузку с привязанными занятиями.");

            _dbContext.TeachingLoads.Remove(load);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
