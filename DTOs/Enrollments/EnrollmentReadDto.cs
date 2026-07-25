namespace StudentRecordsAPI.DTOs.Enrollments
{
    public class EnrollmentReadDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public int CourseId { get; set; }

        public string CourseTitle { get; set; } = string.Empty;

        public DateTime EnrollmentDate { get; set; }

        public string? Grade { get; set; }
    }
}