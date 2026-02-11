namespace Epos.Models
{
    public class Grade
    {
        private Grade() { }

        public int Id { get; private set; }

        public int LessonId { get; private set; }
        public Lesson Lesson { get; private set; } = null!;

        public int StudentId { get; private set; }
        public Student Student { get; private set; } = null!;

        public int Value { get; private set; }

        public Grade(Lesson lesson, Student student, int value, string type)
        {
            Lesson = lesson;
            LessonId = lesson.Id;
            Student = student;
            StudentId = student.Id;
            Value = value;
        }

        public void Update(int value, string type)
        {
            if (value < 2 || value > 5)
                throw new ArgumentException("Оценка должна быть от 2 до 5.");

            Value = value;
        }
    }

}
