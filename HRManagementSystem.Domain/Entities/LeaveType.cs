namespace HRManagementSystem.Domain.Entities;

public class LeaveType
{
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public int MaxDaysPerYear { get; set; }
}
