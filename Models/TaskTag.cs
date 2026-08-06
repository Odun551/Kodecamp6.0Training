namespace ToDoApp.Api.Models
{
    public class TaskTag
    {
        public int Id { get; set; }

        public int TaskItemId { get; set; }

        public TaskItem TaskItem { get; set; } = null!;

        public int TagId { get; set; }

        public Tag Tag { get; set; } = null!;

        public DateTime TaggedAt { get; set; } = DateTime.Now;
    }
}