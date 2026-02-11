using System.Diagnostics;

namespace Epos.Models
{
    public class Lesson
    {
        private Lesson() { }

        public int Id { get; private set; }

        public int TeachingLoadId { get; private set; }
        public TeachingLoad TeachingLoad { get; private set; } = null!;

        public int? DisciplineProgramId { get; private set; }
        public DisciplineProgram? DisciplineProgram { get; private set; }

        public DateTime Date { get; private set; }
        public int? LessonNumber { get; private set; }

        private readonly List<Attendance> attendances = new();
        public IReadOnlyCollection<Attendance> Attendances => attendances.AsReadOnly();

        private readonly List<Grade> grades = new();
        public IReadOnlyCollection<Grade> Grades => grades.AsReadOnly();

        public Lesson(TeachingLoad teachingLoad, DateTime date, int? lessonNumber = null, DisciplineProgram? program = null)
        {
            TeachingLoad = teachingLoad;
            TeachingLoadId = teachingLoad.Id;
            Date = date;
            LessonNumber = lessonNumber;
            DisciplineProgram = program;
            DisciplineProgramId = program?.Id;
        }

        public void Update(DateTime date, int? lessonNumber)
        {
            Date = date;
            LessonNumber = lessonNumber;
        }

        public void SetProgram(DisciplineProgram? program)
        {
            DisciplineProgram = program;
            DisciplineProgramId = program?.Id;
        }
    }

}
