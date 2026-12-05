namespace HRManagementSystem.Domain.Entities;

public class Designation
{
    public int DesignationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
}