namespace Epos.Models
{
    public class ConsultationResult
    {
        private ConsultationResult() { }

        public int Id { get; private set; }

        public int ConsultationId { get; private set; }
        public Consultation Consultation { get; private set; } = null!;

        public int StudentId { get; private set; }
        public Student Student { get; private set; } = null!;

        public bool IsPresent { get; private set; }
        public string? PassedWorksDescription { get; private set; }

        public ConsultationResult(Consultation consultation, Student student, bool isPresent, string? passedWorksDescription)
        {
            Consultation = consultation;
            ConsultationId = consultation.Id;
            Student = student;
            StudentId = student.Id;
            IsPresent = isPresent;
            PassedWorksDescription = passedWorksDescription;
        }
    }

}
