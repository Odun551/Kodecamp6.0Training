using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToDoApp.Api.DTOs.TaskLists;
using ToDoApp.Api.Services.Interfaces;

namespace ToDoApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskListsController : ControllerBase
    {
        private readonly ITaskListService _taskListService;

        public TaskListsController(ITaskListService taskListService)
        {
            _taskListService = taskListService;
        }

        // GET: api/tasklists
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var taskLists = await _taskListService.GetAllAsync(userId, isAdmin);

            return Ok(taskLists);
        }

        // GET: api/tasklists/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            var taskList = await _taskListService.GetByIdAsync(id, userId, isAdmin);

            if (taskList == null)
                return NotFound();

            return Ok(taskList);
        }

        // POST: api/tasklists
        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskListDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var createdTaskList = await _taskListService.CreateAsync(dto, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdTaskList.Id },
                createdTaskList);
        }

        // PUT: api/tasklists/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateTaskListDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            bool updated = await _taskListService.UpdateAsync(id, dto, userId, isAdmin);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/tasklists/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            bool isAdmin = User.IsInRole("Admin");

            bool deleted = await _taskListService.DeleteAsync(id, userId, isAdmin);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
