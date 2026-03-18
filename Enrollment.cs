namespace StudentInformationAPI.Models
{
    public class Enrollment
    {
        public Guid EnrollmentId { get; set; }
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public int Semester { get; set; }
        public int Grade { get; set; }

    }
}
