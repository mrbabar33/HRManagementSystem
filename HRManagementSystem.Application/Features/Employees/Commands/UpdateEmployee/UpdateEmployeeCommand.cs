using MediatR;

namespace HRManagementSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    // IRequest<bool> ka matlab hai ke update kamyab hone par 'true' return hoga
    public class UpdateEmployeeCommand : IRequest<bool>
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public decimal BasicSalary { get; set; }
    }
}