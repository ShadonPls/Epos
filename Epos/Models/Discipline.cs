namespace Epos.Models
{
    public class Discipline
    {
        private Discipline() { }

        public int Id { get; private set; }
        public string Name { get; private set; } = null!;

        private readonly List<DisciplineProgram> programs = new();
        public IReadOnlyCollection<DisciplineProgram> DisciplinePrograms => programs.AsReadOnly();

        private readonly List<TeachingLoad> teachingLoads = new();
        public IReadOnlyCollection<TeachingLoad> TeachingLoads => teachingLoads.AsReadOnly();

        public Discipline(string name)
        {
            Name = name;
        }

        public void Rename(string name)
        {
            Name = name;
        }
    }
}
