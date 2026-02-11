using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Attendances;
using Epos.Models.DTO.Grades;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly AppDbContext _dbContext;

        public AttendanceService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<AttendanceDto>> GetByLessonAsync(int lessonId, CancellationToken ct)
        {
                    return await _dbContext.Attendances
            .Where(a => a.LessonId == lessonId)
            .AsNoTracking()
            .Select(a => new
            {
                a.Id,
                a.StudentId,
                StudentLastName = a.Student.LastName,
                StudentFirstName = a.Student.FirstName,
                a.MissedMinutes,
                a.ExcuseFilePath
            })
            .OrderBy(x => x.StudentLastName)
            .ThenBy(x => x.StudentFirstName)
            .Select(x => new AttendanceDto(
                x.Id,
                x.StudentId,
                $"{x.StudentLastName} {x.StudentFirstName}".Trim(),
                x.MissedMinutes,
                x.ExcuseFilePath
            ))
            .ToListAsync(ct);
        }

        public async Task<AttendanceDto> CreateAsync(CreateAttendanceRequest request, CancellationToken ct)
        {
            var lesson = await _dbContext.Lessons.FindAsync(new object?[] { request.LessonId }, ct);
            var student = await _dbContext.Students.FindAsync(new object?[] { request.StudentId }, ct);

            if (lesson == null)
                throw new KeyNotFoundException($"Занятие с ID {request.LessonId} не найдено.");
            if (student == null)
                throw new KeyNotFoundException($"Студент с ID {request.StudentId} не найден.");

            if (request.MissedMinutes <= 0)
                throw new ArgumentException("Количество пропущенных минут должно быть больше 0.");

            var attendance = new Attendance(lesson, student, request.MissedMinutes, request.ExcuseFilePath);
            _dbContext.Attendances.Add(attendance);

            await _dbContext.SaveChangesAsync(ct);

            return new AttendanceDto(
                attendance.Id,
                attendance.StudentId,
                $"{student.LastName} {student.FirstName}".Trim(),
                attendance.MissedMinutes,
                attendance.ExcuseFilePath
            );
        }

        public async Task<AttendanceDto> UpdateAsync(int id, UpdateAttendanceRequest request, CancellationToken ct)
        {
            var attendance = await _dbContext.Attendances
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (attendance == null)
                throw new KeyNotFoundException($"Пропуск с ID {id} не найден.");

            attendance.Update(request.MissedMinutes, request.ExcuseFilePath);

            await _dbContext.SaveChangesAsync(ct);

            return new AttendanceDto(
                attendance.Id,
                attendance.StudentId,
                $"{attendance.Student.LastName} {attendance.Student.FirstName}".Trim(),
                attendance.MissedMinutes,
                attendance.ExcuseFilePath
            );
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var attendance = await _dbContext.Attendances.FindAsync(new object?[] { id }, ct);
            if (attendance == null)
                return;

            _dbContext.Attendances.Remove(attendance);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
