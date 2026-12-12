using MediatR;
using HRManagementSystem.Application.DTOs.Departments;

namespace HRManagementSystem.Application.Features.Departments.Queries.GetAllDepartments
{
    // IRequest<List<DepartmentDto>> ka matlab hai ke humein DepartmentDto ki list chahiye
    public class GetAllDepartmentsQuery : IRequest<List<DepartmentDto>>
    {
    }
}