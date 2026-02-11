using Epos.Data;
using Epos.Interfaces;
using Epos.Models;
using Epos.Models.DTO.Consultation;
using Microsoft.EntityFrameworkCore;


namespace Epos.Services;

public class ConsultationService : IConsultationService
{
    private readonly AppDbContext _dbContext;

    public ConsultationService(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyCollection<ConsultationDto>> GetAllAsync(CancellationToken ct)
    {
            return await _dbContext.Consultations
         .AsNoTracking()
         .Select(c => new
         {
             c.Id,
             c.TeacherId,
             TeacherLastName = c.Teacher.LastName,
             TeacherFirstName = c.Teacher.FirstName,
             TeacherMiddleName = c.Teacher.MiddleName,
             c.GroupId,
             GroupName = c.Group.Name,
             c.Date,
             c.Description,
             ConsultationResultsCount = c.ConsultationResults.Count()
         })
         .OrderBy(x => x.Date)
         .Select(x => new ConsultationDto(
             x.Id,
             x.TeacherId,
             $"{x.TeacherLastName} {x.TeacherFirstName} {x.TeacherMiddleName}".Trim(),
             x.GroupId,
             x.GroupName,
             x.Date,
             x.Description,
             x.ConsultationResultsCount
         ))
         .ToListAsync(ct);
    }

    public async Task<ConsultationDto> CreateAsync(CreateConsultationRequest request, CancellationToken ct)
    {
        var teacher = await _dbContext.Teachers.FindAsync(new object?[] { request.TeacherId }, ct);
        var group = await _dbContext.Groups.FindAsync(new object?[] { request.GroupId }, ct);

        if (teacher == null || group == null)
            throw new KeyNotFoundException("Учитель или группа не найдены.");

        var consultation = new Consultation(teacher, group, request.Date, request.Description);
        _dbContext.Consultations.Add(consultation);
        await _dbContext.SaveChangesAsync(ct);

        return new ConsultationDto(
            consultation.Id, teacher.Id, teacher.GetFullName(), group.Id, group.Name,
            consultation.Date, consultation.Description, 0
        );
    }

    public async Task<ConsultationDto> UpdateAsync(int id, UpdateConsultationRequest request, CancellationToken ct)
    {
        var consultation = await _dbContext.Consultations
            .Include(c => c.Teacher)
            .Include(c => c.Group)
            .Include(c => c.ConsultationResults)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (consultation == null)
            throw new KeyNotFoundException($"Консультация с ID {id} не найдена.");

        consultation.Update(request.Date, request.Description);
        await _dbContext.SaveChangesAsync(ct);

        return new ConsultationDto(
            consultation.Id, consultation.TeacherId, consultation.Teacher.GetFullName(),
            consultation.GroupId, consultation.Group.Name, consultation.Date,
            consultation.Description, consultation.ConsultationResults.Count
        );
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var consultation = await _dbContext.Consultations
            .Include(c => c.ConsultationResults )
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (consultation == null) return;

        if (consultation.ConsultationResults.Any())
            throw new InvalidOperationException("Нельзя удалить консультацию с результатами.");

        _dbContext.Consultations.Remove(consultation);
        await _dbContext.SaveChangesAsync(ct);
    }
}
