namespace Epos.Models
{
    public class Group
    {
        private Group() { }

        public int Id { get; private set; }
        public string Name { get; private set; } = null!;

        private readonly List<Student> _students = new();
        public IReadOnlyCollection<Student> Students => _students.AsReadOnly();

        private readonly List<TeachingLoad> _teachingLoads = new();
        public IReadOnlyCollection<TeachingLoad> TeachingLoads => _teachingLoads.AsReadOnly();

        private readonly List<Consultation> consultations = new();
        public IReadOnlyCollection<Consultation> Consultations => consultations.AsReadOnly();

        public Group(string name)
        {
            Name = name;
        }
        public void Rename(string name)
        {
            Name = name;
        }
    }

}
