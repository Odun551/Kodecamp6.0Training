using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 6)]
        public int Credits { get; set; }

        // Every course belongs to one department
        [Required]
        public int DepartmentId { get; set; }

        // Navigation Property
        public Department? Department { get; set; }

        // One course can have many enrollments
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}