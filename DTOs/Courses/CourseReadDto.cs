namespace StudentRecordsAPI.DTOs.Courses
{
    public class CourseReadDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int Credits { get; set; }

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }
}