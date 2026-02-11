namespace Epos.Models
{
    public class Teacher
    {
        private Teacher() { }

        public int Id { get; private set; }
        public string LastName { get; private set; } = null!;
        public string FirstName { get; private set; } = null!;
        public string? MiddleName { get; private set; }

        public int UserId { get; private set; }
        public User User { get; private set; } = null!;

        private readonly List<TeachingLoad> _teachingLoads = new();
        public IReadOnlyCollection<TeachingLoad> TeachingLoads => _teachingLoads.AsReadOnly();

        private readonly List<Consultation> consultations = new();
        public IReadOnlyCollection<Consultation> Consultations => consultations.AsReadOnly();

        public Teacher(string lastName, string firstName, string? middleName, User user)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            User = user;
            UserId = user.Id;
        }

        public string GetFullName() => $"{LastName} {FirstName} {MiddleName}".Trim();
        public void UpdatePersonalData(string lastName, string firstName, string? middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }
    }

}
