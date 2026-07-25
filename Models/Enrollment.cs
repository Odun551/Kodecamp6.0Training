using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        // Student
        [Required]
        public int StudentId { get; set; }

        // Navigation Property
        public Student? Student { get; set; }

        // Course
        [Required]
        public int CourseId { get; set; }

        // Navigation Property
        public Course? Course { get; set; }

        // Defaults to the current date and time
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        // A student may not have been graded yet, so this property is nullable
        public string? Grade { get; set; }
    }
}