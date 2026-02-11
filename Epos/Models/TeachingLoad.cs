namespace Epos.Models
{
    public class TeachingLoad
    {
        private TeachingLoad() { }

        public int Id { get; private set; }

        public int TeacherId { get; private set; }
        public Teacher Teacher { get; private set; } = null!;

        public int GroupId { get; private set; }
        public Group Group { get; private set; } = null!;

        public int DisciplineId { get; private set; }
        public Discipline Discipline { get; private set; } = null!;

        public int LectureHours { get; private set; }
        public int PracticeHours { get; private set; }
        public int ConsultationHours { get; private set; }
        public int CourseworkHours { get; private set; }
        public int ExamHours { get; private set; }

        private readonly List<Lesson> lessons = new();
        public IReadOnlyCollection<Lesson> Lessons => lessons.AsReadOnly();

        public TeachingLoad(
            Teacher teacher,
            Group group,
            Discipline discipline,
            int lectureHours,
            int practiceHours,
            int consultationHours,
            int courseworkHours,
            int examHours)
        {
            Teacher = teacher;
            TeacherId = teacher.Id;
            Group = group;
            GroupId = group.Id;
            Discipline = discipline;
            DisciplineId = discipline.Id;
            LectureHours = lectureHours;
            PracticeHours = practiceHours;
            ConsultationHours = consultationHours;
            CourseworkHours = courseworkHours;
            ExamHours = examHours;
        }


        public void UpdateHours(
        int lectureHours,
        int practiceHours,
        int consultationHours,
        int courseworkHours,
        int examHours)
        {
            if (lectureHours < 0 || practiceHours < 0 || consultationHours < 0 ||
                courseworkHours < 0 || examHours < 0)
            {
                throw new ArgumentException("Количество часов не может быть отрицательным.");
            }

            LectureHours = lectureHours;
            PracticeHours = practiceHours;
            ConsultationHours = consultationHours;
            CourseworkHours = courseworkHours;
            ExamHours = examHours;
        }
    }

}
