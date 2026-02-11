namespace Epos.Models
{
    public class Attendance
    {
        private Attendance() { }

        public int Id { get; private set; }

        public int LessonId { get; private set; }
        public Lesson Lesson { get; private set; } = null!;

        public int StudentId { get; private set; }
        public Student Student { get; private set; } = null!;

        public int MissedMinutes { get; private set; }
        public string? ExcuseFilePath { get; private set; }

        public Attendance(Lesson lesson, Student student, int missedMinutes, string? excuseFilePath)
        {
            Lesson = lesson;
            LessonId = lesson.Id;
            Student = student;
            StudentId = student.Id;
            MissedMinutes = missedMinutes;
            ExcuseFilePath = excuseFilePath;
        }

        public void Update(int missedMinutes, string? excuseFilePath)
        {
            if (missedMinutes <= 0)
                throw new ArgumentException("Количество пропущенных минут должно быть больше 0.");

            MissedMinutes = missedMinutes;
            ExcuseFilePath = excuseFilePath;
        }
    }

}
