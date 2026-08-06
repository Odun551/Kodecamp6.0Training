using System.ComponentModel.DataAnnotations;

namespace ToDoApp.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Member";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<TaskList> TaskLists { get; set; } = new List<TaskList>();
    }
}