using MediatR;

namespace HRManagementSystem.Application.Features.Employees.Commands.CreateEmployee
{
    // IRequest<int> ka matlab hai ke yeh command ek ID (int) return karegi
    public class CreateEmployeeCommand : IRequest<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateOnly JoiningDate { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public decimal BasicSalary { get; set; }
    }
}