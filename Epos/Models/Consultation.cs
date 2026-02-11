namespace Epos.Models
{
    public class Consultation
    {
        private Consultation() { }

        public int Id { get; private set; }

        public int TeacherId { get; private set; }
        public Teacher Teacher { get; private set; } = null!;

        public int GroupId { get; private set; }
        public Group Group { get; private set; } = null!;

        public DateTime Date { get; private set; }
        public string? Description { get; private set; }

        private readonly List<ConsultationResult> results = new();
        public IReadOnlyCollection<ConsultationResult> ConsultationResults => results.AsReadOnly();

        public Consultation(Teacher teacher, Group group, DateTime date, string? description)
        {
            Teacher = teacher;
            TeacherId = teacher.Id;
            Group = group;
            GroupId = group.Id;
            Date = date;
            Description = description;
        }

        public void Update(DateTime date, string? description)
        {
            Date = date;
            Description = description;
        }
    }

}
