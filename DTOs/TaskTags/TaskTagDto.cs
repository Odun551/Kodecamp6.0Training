namespace ToDoApp.Api.DTOs.TaskTags
{
    public class TaskTagDto
    {
        public int TagId { get; set; }

        public string TagName { get; set; } = string.Empty;

        public DateTime TaggedAt { get; set; }
    }
}