using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Students;
using Microsoft.EntityFrameworkCore;

namespace Epos.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _dbContext;

    public StudentService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<StudentDto>> GetAllAsync(CancellationToken cancellationToken)
    {
                return await _dbContext.Students
            .AsNoTracking()
            .OrderBy(s => s.Group.Name)
            .ThenBy(s => s.LastName)
            .Select(s => new
            {
                s.Id,
                s.LastName,
                s.FirstName,
                s.MiddleName,
                s.GroupId,
                GroupName = s.Group.Name,
                s.ExpulsionDate
            })
            .Select(x => new StudentDto(
                x.Id,
                $"{x.LastName} {x.FirstName} {x.MiddleName}".Trim(),
                x.GroupId,
                x.GroupName,
                x.ExpulsionDate
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<StudentDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.Students
            .Include(s => s.Group)
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new StudentDto(
                s.Id,
                $"{s.LastName} {s.FirstName} {s.MiddleName}".Trim(),
                s.GroupId,
                s.Group.Name,
                s.ExpulsionDate
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<StudentDto> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var group = await _dbContext.Groups.FindAsync(new object?[] { request.GroupId }, cancellationToken);
        if (group == null)
            throw new KeyNotFoundException($"Группа с ID {request.GroupId} не найдена.");

        var student = new Student(request.LastName, request.FirstName, request.MiddleName, group, request.userId);
        _dbContext.Students.Add(student);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new StudentDto(
            student.Id,
            $"{student.LastName} {student.FirstName} {student.MiddleName}".Trim(),
            student.GroupId,
            group.Name,
            student.ExpulsionDate
        );
    }

    public async Task<StudentDto> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await _dbContext.Students
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student == null)
            throw new KeyNotFoundException($"Студент с ID {id} не найден.");

        student.UpdatePersonalData(request.LastName, request.FirstName, request.MiddleName);

        if (request.GroupId.HasValue)
        {
            var newGroup = await _dbContext.Groups.FindAsync(new object?[] { request.GroupId.Value }, cancellationToken);
            if (newGroup == null)
                throw new KeyNotFoundException($"Группа с ID {request.GroupId} не найдена.");

            student.ChangeGroup(newGroup);
        }

        student.SetExpulsionDate(request.ExpulsionDate);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new StudentDto(
            student.Id,
            $"{student.LastName} {student.FirstName} {student.MiddleName}".Trim(),
            student.GroupId,
            student.Group.Name,
            student.ExpulsionDate
        );
    }


    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await _dbContext.Students
            .Include(s => s.Attendances)
            .Include(s => s.Grades)
            .Include(s => s.ConsultationResults)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student == null)
            return;

        if (student.Attendances.Any() || student.Grades.Any() || student.ConsultationResults.Any())
            throw new InvalidOperationException(
                $"Нельзя удалить студента с ID {id}: есть пропуски, оценки или результаты консультаций."
            );

        _dbContext.Students.Remove(student);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
