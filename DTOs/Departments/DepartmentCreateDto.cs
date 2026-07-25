using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.DTOs.Departments
{
    public class DepartmentCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty;
    }
}
