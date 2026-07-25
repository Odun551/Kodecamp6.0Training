namespace StudentRecordsAPI.DTOs.Departments
{
    public class DepartmentReadDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
    }
}