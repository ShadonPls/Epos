using System.Diagnostics;

namespace Epos.Models
{
    public class Student
    {
        private Student() { }

        public int Id { get; private set; }
        public string LastName { get; private set; } = null!;
        public string FirstName { get; private set; } = null!;
        public string MiddleName { get; private set; }

        public int GroupId { get; private set; }
        public Group Group { get; private set; } = null!;
        public DateTime? ExpulsionDate { get; private set; }

        public int UserId { get; private set; }
        public User User { get; private set; }

        private readonly List<Attendance> attendances = new();
        public IReadOnlyCollection<Attendance> Attendances => attendances.AsReadOnly();

        private readonly List<Grade> grades = new();
        public IReadOnlyCollection<Grade> Grades => grades.AsReadOnly();

        private readonly List<ConsultationResult> consultationResults = new();
        public IReadOnlyCollection<ConsultationResult> ConsultationResults => consultationResults.AsReadOnly();

        public Student(string lastName, string firstName, string? middleName, Group group, int userId)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            Group = group;
            GroupId = group.Id;
            UserId = userId;
        }

        public void UpdatePersonalData(string lastName, string firstName, string? middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        public void ChangeGroup(Group newGroup)
        {
            ArgumentNullException.ThrowIfNull(newGroup);
            Group = newGroup;
            GroupId = newGroup.Id;
        }

        public void SetExpulsionDate(DateTime? date) => ExpulsionDate = date;
    }

}
