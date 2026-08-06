using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToDoApp.Api.DTOs.TaskTags;
using ToDoApp.Api.Services.Interfaces;

namespace ToDoApp.Api.Controllers
{
    [Route("api/tasks/{taskId}/tags")]
    [ApiController]
    [Authorize]
    public class TaskTagsController : ControllerBase
    {
        private readonly ITaskTagService _taskTagService;

        public TaskTagsController(ITaskTagService taskTagService)
        {
            _taskTagService = taskTagService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskTags(int taskId)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var tags = await _taskTagService.GetTaskTagsAsync(taskId, userId, isAdmin);

            return Ok(tags);
        }

        [HttpPost]
        public async Task<IActionResult> AssignTag(int taskId, AssignTagDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var result = await _taskTagService.AssignTagAsync(taskId, dto, userId, isAdmin);

            if (result == null)
                return BadRequest("Unable to assign tag.");

            return Ok(result);
        }
    }
}