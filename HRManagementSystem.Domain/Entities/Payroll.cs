namespace HRManagementSystem.Domain.Entities;

public class Payroll
{
    public int PayrollId { get; set; }
    public int EmployeeId { get; set; }
    public int PayMonth { get; set; }
    public int PayYear { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetSalary { get; private set; }
}