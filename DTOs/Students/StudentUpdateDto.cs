using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.DTOs.Students
{
    public class StudentUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(16, 100)]
        public int Age { get; set; }

        public DateTime EnrolmentDate { get; set; }

        [Required]
        public int DepartmentId { get; set; }
    }
}