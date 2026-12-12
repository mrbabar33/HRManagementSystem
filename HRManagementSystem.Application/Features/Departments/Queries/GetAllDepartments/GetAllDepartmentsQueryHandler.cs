using MediatR;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.Common.Interfaces;
using HRManagementSystem.Application.DTOs.Departments;

namespace HRManagementSystem.Application.Features.Departments.Queries.GetAllDepartments
{
    public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, List<DepartmentDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllDepartmentsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            // Database se data lana
            var departments = await _context.Departments.ToListAsync(cancellationToken);

            // Data ko DTO mein convert karna (ab sirf DepartmentName hai)
            var departmentDtos = departments.Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName // Yahan Name aur Description hata diya hai
            }).ToList();

            return departmentDtos;
        }
    }
}