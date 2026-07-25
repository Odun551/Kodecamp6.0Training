using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty;

        // One Department has many Students
        public ICollection<Student> Students { get; set; } = new List<Student>();

        // One Department has many Courses
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}