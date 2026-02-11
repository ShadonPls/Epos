using Epos.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Epos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();

    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<DisciplineProgram> DisciplinePrograms => Set<DisciplineProgram>();
    public DbSet<TeachingLoad> TeachingLoads => Set<TeachingLoad>();
    public DbSet<Lesson> Lessons => Set<Lesson>();

    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<ConsultationResult> ConsultationResults => Set<ConsultationResult>();

    public DbSet<ErrorLog> ErrorLogs => Set<ErrorLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
