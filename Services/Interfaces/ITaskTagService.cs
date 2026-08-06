using ToDoApp.Api.DTOs.TaskTags;

namespace ToDoApp.Api.Services.Interfaces
{
    public interface ITaskTagService
    {
        Task<IEnumerable<TaskTagDto>> GetTaskTagsAsync(int taskId, int userId, bool isAdmin);

        Task<TaskTagDto?> AssignTagAsync(int taskId, AssignTagDto dto, int userId, bool isAdmin);
    }
}