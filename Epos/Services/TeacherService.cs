using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Teacher;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _dbContext;

        public TeacherService(AppDbContext dbContext) => _dbContext = dbContext;

        public async Task<IReadOnlyCollection<TeacherDto>> GetAllAsync(CancellationToken ct)
        {
                    return await _dbContext.Teachers
            .Include(t => t.User)
            .AsNoTracking()
            .Select(t => new
            {
                t.Id,
                t.LastName,
                t.FirstName,
                t.MiddleName,
                t.UserId,
                UserLogin = t.User.Login
            })
            .OrderBy(x => x.LastName)
            .Select(x => new TeacherDto(
                x.Id,
                x.LastName,
                x.FirstName,
                x.MiddleName,
                $"{x.LastName} {x.FirstName} {x.MiddleName}".Trim(),
                x.UserId,
                x.UserLogin
            ))
            .ToListAsync(ct);
        }

        public async Task<TeacherDto> CreateAsync(CreateTeacherRequest request, CancellationToken ct)
        {
            var user = await _dbContext.Users.FindAsync(new object?[] { request.UserId }, ct);
            if (user == null || user.Teacher != null)
                throw new InvalidOperationException("Пользователь не найден или уже привязан к преподавателю.");

            var teacher = new Teacher(request.LastName, request.FirstName, request.MiddleName, user);
            _dbContext.Teachers.Add(teacher);
            await _dbContext.SaveChangesAsync(ct);

            return new TeacherDto(
                teacher.Id, teacher.LastName, teacher.FirstName, teacher.MiddleName,
                teacher.GetFullName(), teacher.UserId, user.Login
            );
        }

        public async Task<TeacherDto> UpdateAsync(int id, UpdateTeacherRequest request, CancellationToken ct)
        {
            var teacher = await _dbContext.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id, ct);

            if (teacher == null)
                throw new KeyNotFoundException($"Преподаватель с ID {id} не найден.");

            teacher.UpdatePersonalData(request.LastName, request.FirstName, request.MiddleName);
            await _dbContext.SaveChangesAsync(ct);

            return new TeacherDto(
                teacher.Id, teacher.LastName, teacher.FirstName, teacher.MiddleName,
                teacher.GetFullName(), teacher.UserId, teacher.User.Login
            );
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var teacher = await _dbContext.Teachers
                .Include(t => t.TeachingLoads)
                .Include(t => t.Consultations)
                .FirstOrDefaultAsync(t => t.Id == id, ct);

            if (teacher == null) return;

            if (teacher.TeachingLoads.Any() || teacher.Consultations.Any())
                throw new InvalidOperationException("Нельзя удалить преподавателя с нагрузкой или консультациями.");

            _dbContext.Teachers.Remove(teacher);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
