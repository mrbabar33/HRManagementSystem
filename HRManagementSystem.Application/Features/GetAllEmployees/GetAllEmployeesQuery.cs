using MediatR;
using HRManagementSystem.Application.DTOs.Employees;

namespace HRManagementSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    // Yeh class MediatR ko batati hai ke "Mujhe saare employees ki list (EmployeeDto) chahiye"
    public class GetAllEmployeesQuery : IRequest<List<EmployeeDto>>
    {
    }
}