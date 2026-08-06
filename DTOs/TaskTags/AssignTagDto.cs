using System.ComponentModel.DataAnnotations;

namespace ToDoApp.Api.DTOs.TaskTags
{
    public class AssignTagDto
    {
        [Required]
        public int TagId { get; set; }
    }
}