using Microsoft.EntityFrameworkCore;
using ToDoApp.Api.Data;
using ToDoApp.Api.DTOs.TaskTags;
using ToDoApp.Api.Models;
using ToDoApp.Api.Services.Interfaces;

namespace ToDoApp.Api.Services.Implementations
{
    public class TaskTagService : ITaskTagService
    {
        private readonly AppDbContext _context;

        public TaskTagService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskTagDto>> GetTaskTagsAsync(int taskId, int userId, bool isAdmin)
        {
            var task = await _context.TaskItems
                .Include(t => t.TaskList)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return new List<TaskTagDto>();

            if (!isAdmin && task.TaskList.UserId != userId)
                return new List<TaskTagDto>();

            return await _context.TaskTags
                .Where(tt => tt.TaskItemId == taskId)
                .Include(tt => tt.Tag)
                .Select(tt => new TaskTagDto
                {
                    TagId = tt.TagId,
                    TagName = tt.Tag.Name,
                    TaggedAt = tt.TaggedAt
                })
                .ToListAsync();
        }

        public async Task<TaskTagDto?> AssignTagAsync(int taskId, AssignTagDto dto, int userId, bool isAdmin)
        {
            var task = await _context.TaskItems
                .Include(t => t.TaskList)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return null;

            if (!isAdmin && task.TaskList.UserId != userId)
                return null;

            var tag = await _context.Tags.FindAsync(dto.TagId);

            if (tag == null)
                return null;

            bool exists = await _context.TaskTags.AnyAsync(tt =>
                tt.TaskItemId == taskId &&
                tt.TagId == dto.TagId);

            if (exists)
                return null;

            var taskTag = new TaskTag
            {
                TaskItemId = taskId,
                TagId = dto.TagId,
                TaggedAt = DateTime.Now
            };

            _context.TaskTags.Add(taskTag);

            await _context.SaveChangesAsync();

            return new TaskTagDto
            {
                TagId = tag.Id,
                TagName = tag.Name,
                TaggedAt = taskTag.TaggedAt
            };
        }
    }
}