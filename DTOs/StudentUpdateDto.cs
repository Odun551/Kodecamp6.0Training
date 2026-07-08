using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.DTOs
{
    public class StudentUpdateDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        public int Age { get; set; }
    }
}
