using Microsoft.AspNetCore.Mvc;
using StudentRecordsAPI.DTOs.Departments;
using StudentRecordsAPI.Services;

namespace StudentRecordsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/departments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentReadDto>>> GetDepartments()
        {
            var departments = await _departmentService.GetAllAsync();
            return Ok(departments);
        }

        // GET: api/departments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentReadDto>> GetDepartment(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);

            if (department == null)
                return NotFound();

            return Ok(department);
        }

        // POST: api/departments
        [HttpPost]
        public async Task<ActionResult<DepartmentReadDto>> CreateDepartment(DepartmentCreateDto dto)
        {
            try
            {
                var department = await _departmentService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetDepartment),
                    new { id = department.Id },
                    department);
            }
            catch (InvalidOperationException ex)
            {
                // Duplicate department name
                return Conflict(ex.Message);
            }
        }
    }
}