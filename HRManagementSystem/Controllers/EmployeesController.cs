using MediatR;
using Microsoft.AspNetCore.Mvc;
using HRManagementSystem.Application.Features.Employees.Queries.GetAllEmployees;
using HRManagementSystem.Application.DTOs.Employees;

namespace HRManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmployeesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllEmployeesQuery());
            return Ok(result);
        }
    }
}