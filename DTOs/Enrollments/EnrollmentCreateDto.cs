using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.DTOs.Enrollments
{
    public class EnrollmentCreateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public string? Grade { get; set; }
    }
}