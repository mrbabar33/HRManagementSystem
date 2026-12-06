using HRManagementSystem.Application.Common.Interfaces;
using HRManagementSystem.Application.DTOs.Employees;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.TestModels.ConferencePlanner;

namespace HRManagementSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    public class GetAllEmployeesQueryHandler : IRequestHandler<GetAllEmployeesQuery, List<EmployeeDto>>
    {
        // Yahan Interface use kiya hai (Infrastructure ka nahi)
        private readonly IApplicationDbContext _context;

        public GetAllEmployeesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            // 1. Database se data lana
            var employees = await _context.Employees.ToListAsync(cancellationToken);

            // 2. Data ko DTO mein convert karna (Manual Mapping)
            var employeeDtos = employees.Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                FullName = e.FirstName + " " + e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                JoiningDate = e.JoiningDate
                // Agar aapke EmployeeDto mein DepartmentName hai, toh aapko yahan e.Department.Name likhna padega (agar navigation property ho).
            }).ToList();

            // 3. Data wapas bhejna
            return employeeDtos;
        }
    }
}