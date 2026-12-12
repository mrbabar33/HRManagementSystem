using MediatR;
using Microsoft.AspNetCore.Mvc;
using HRManagementSystem.Application.Features.Departments.Queries.GetAllDepartments;
using HRManagementSystem.Application.DTOs.Departments;

namespace HRManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DepartmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<DepartmentDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllDepartmentsQuery());
            return Ok(result);
        }
    }
}