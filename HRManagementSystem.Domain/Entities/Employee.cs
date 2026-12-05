namespace HRManagementSystem.Domain.Entities;

public class Employee
{
    public int EmployeeId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateOnly JoiningDate { get; set; }
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }
    public decimal BasicSalary { get; set; }
}