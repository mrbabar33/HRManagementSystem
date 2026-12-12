using MediatR;
using HRManagementSystem.Application.Common.Interfaces;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public CreateEmployeeCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            // 1. Naya Employee object banaya
            var employee = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                JoiningDate = request.JoiningDate,
                DepartmentId = request.DepartmentId,
                DesignationId = request.DesignationId,
                BasicSalary = request.BasicSalary
            };

            // 2. Database mein add kiya
            _context.Employees.Add(employee);

            // 3. Database mein save kiya
            await _context.SaveChangesAsync(cancellationToken);

            // 4. Naye employee ki ID return ki
            return employee.EmployeeId;
        }
    }
}