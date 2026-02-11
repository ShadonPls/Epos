namespace Epos.Models
{
    public class DisciplineProgram
    {
        private DisciplineProgram() { }

        public int Id { get; private set; }

        public int DisciplineId { get; private set; }
        public Discipline Discipline { get; private set; } = null!;

        public string Theme { get; private set; } = null!;
        public string LessonType { get; private set; } = null!;
        public int Hours { get; private set; }

        private readonly List<Lesson> lessons = new();
        public IReadOnlyCollection<Lesson> Lessons => lessons.AsReadOnly();

        public DisciplineProgram(Discipline discipline, string theme, string lessonType, int hours)
        {
            Discipline = discipline;
            DisciplineId = discipline.Id;
            Theme = theme;
            LessonType = lessonType;
            Hours = hours;
        }

        public void Update(string theme, string lessonType, int hours)
        {
            if (string.IsNullOrWhiteSpace(theme) || string.IsNullOrWhiteSpace(lessonType) || hours <= 0)
                throw new ArgumentException("Некорректные данные.");

            Theme = theme;
            LessonType = lessonType;
            Hours = hours;
        }
        

    }

}
