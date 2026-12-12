namespace HRManagementSystem.Application.DTOs.Departments
{
    // Data frontend ko bhejne ke liye (Response)
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }

    // Data frontend se lene ke liye (Request/Create)
    public class CreateDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
    }
}