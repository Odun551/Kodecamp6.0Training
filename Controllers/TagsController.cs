using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoApp.Api.DTOs.Tags;
using ToDoApp.Api.Services.Interfaces;

namespace ToDoApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        // GET: api/tags
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tags = await _tagService.GetAllAsync();
            return Ok(tags);
        }

        // POST: api/tags
        [HttpPost]
        public async Task<IActionResult> Create(CreateTagDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var tag = await _tagService.CreateAsync(dto);

            if (tag == null)
                return Conflict("Tag already exists.");

            return CreatedAtAction(nameof(GetAll), new { id = tag.Id }, tag);
        }
    }
}