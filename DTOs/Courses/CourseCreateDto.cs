using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.DTOs.Courses
{
    public class CourseCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 6)]
        public int Credits { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }
}