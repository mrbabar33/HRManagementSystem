using MediatR;

namespace HRManagementSystem.Application.Features.Employees.Commands.DeleteEmployee
{
    // IRequest<bool> ka matlab hai ke delete hone par 'true' ya 'false' return hoga
    public class DeleteEmployeeCommand : IRequest<bool>
    {
        public int EmployeeId { get; set; }
    }
}