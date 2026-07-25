using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(16, 100)]
        public int Age { get; set; }

        public DateTime EnrolmentDate { get; set; } = DateTime.Now;

        //Every student belongs to one department
        [Required]
        public int DepartmentId { get; set; }

        // Navigation Property
        public Department? Department { get; set; }

        // One student can have many enrollments
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}