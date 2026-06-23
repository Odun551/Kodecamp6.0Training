using System.ComponentModel.DataAnnotations;

namespace StudentRecordsAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        public int Age { get; set; }

        public DateTime EnrolmentDate { get; set; } = DateTime.Now;
    }
}