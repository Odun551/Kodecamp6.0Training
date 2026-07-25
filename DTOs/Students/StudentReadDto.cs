namespace StudentRecordsAPI.DTOs.Students
{
    public class StudentReadDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }

        public DateTime EnrolmentDate { get; set; }

        // Department information
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        // List of enrolled course titles
        public List<string> Courses { get; set; } = new();
    }
}