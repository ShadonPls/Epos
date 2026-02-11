using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Grades;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class GradeService : IGradeService
    {
        private readonly AppDbContext _dbContext;

        public GradeService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<GradeDto>> GetByLessonAsync(int lessonId, CancellationToken ct)
        {
                    return await _dbContext.Grades
            .Where(g => g.LessonId == lessonId)
            .AsNoTracking()
            .Select(g => new
            {
                g.Id,
                g.StudentId,
                StudentLastName = g.Student.LastName,
                StudentFirstName = g.Student.FirstName,
                g.Value
            })
            .OrderBy(x => x.StudentLastName)
            .ThenBy(x => x.StudentFirstName)
            .Select(x => new GradeDto(
                x.Id,
                x.StudentId,
                $"{x.StudentLastName} {x.StudentFirstName}".Trim(),
                x.Value
            ))
            .ToListAsync(ct);
        }

        public async Task<GradeDto> CreateAsync(CreateGradeRequest request, CancellationToken ct)
        {
            var lesson = await _dbContext.Lessons.FindAsync(new object?[] { request.LessonId }, ct);
            var student = await _dbContext.Students.FindAsync(new object?[] { request.StudentId }, ct);

            if (lesson == null)
                throw new KeyNotFoundException($"Занятие с ID {request.LessonId} не найдено.");
            if (student == null)
                throw new KeyNotFoundException($"Студент с ID {request.StudentId} не найден.");

            if (request.Value < 2 || request.Value > 5)
                throw new ArgumentException("Оценка должна быть от 2 до 5.");

            var grade = new Grade(lesson, student, request.Value, request.Type);
            _dbContext.Grades.Add(grade);

            await _dbContext.SaveChangesAsync(ct);

            return new GradeDto(
                grade.Id,
                grade.StudentId,
                $"{student.LastName} {student.FirstName}".Trim(),
                grade.Value
            );
        }

        public async Task<GradeDto> UpdateAsync(int id, UpdateGradeRequest request, CancellationToken ct)
        {
            var grade = await _dbContext.Grades
                .Include(g => g.Student)
                .FirstOrDefaultAsync(g => g.Id == id, ct);

            if (grade == null)
                throw new KeyNotFoundException($"Оценка с ID {id} не найдена.");

            grade.Update(request.Value, request.Type);

            await _dbContext.SaveChangesAsync(ct);

            return new GradeDto(
                grade.Id,
                grade.StudentId,
                $"{grade.Student.LastName} {grade.Student.FirstName}".Trim(),
                grade.Value
            );
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var grade = await _dbContext.Grades.FindAsync(new object?[] { id }, ct);
            if (grade == null)
                return;

            _dbContext.Grades.Remove(grade);
            await _dbContext.SaveChangesAsync(ct);
        }

    }

}
