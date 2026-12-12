using MediatR;
using Microsoft.AspNetCore.Mvc;
using HRManagementSystem.Application.Features.Employees.Queries.GetAllEmployees;
using HRManagementSystem.Application.Features.Employees.Commands.CreateEmployee;
using HRManagementSystem.Application.Features.Employees.Commands.UpdateEmployee;
using HRManagementSystem.Application.Features.Employees.Commands.DeleteEmployee;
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

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateEmployeeCommand command)
        {
            var employeeId = await _mediator.Send(command);
            return Ok(employeeId);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> Update(int id, UpdateEmployeeCommand command)
        {
            if (id != command.EmployeeId)
            {
                return BadRequest("ID mismatch between URL and Body.");
            }

            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound("Employee not found.");
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteEmployeeCommand { EmployeeId = id });

            if (!result)
            {
                return NotFound("Employee not found.");
            }

            return Ok(result);
        }
    }
}