using MediatR;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.Common.Interfaces;

namespace HRManagementSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateEmployeeCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            // 1. Database se employee dhoondein
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == request.EmployeeId, cancellationToken);

            // Agar employee nahi mila to false return karein
            if (employee == null)
            {
                return false;
            }

            // 2. Nayi values update karein
            employee.FirstName = request.FirstName;
            employee.LastName = request.LastName;
            employee.Email = request.Email;
            employee.Phone = request.Phone;
            employee.DepartmentId = request.DepartmentId;
            employee.DesignationId = request.DesignationId;
            employee.BasicSalary = request.BasicSalary;

            // 3. Database mein save karein
            await _context.SaveChangesAsync(cancellationToken);

            return true; // Update kamyab hua
        }
    }
}