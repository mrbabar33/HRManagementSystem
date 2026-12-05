using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public DepartmentsController(AppDbContext context)
    {
        _context = context;
    }

    // Read: sab departments
    [HttpGet]
    public async Task<ActionResult<List<Department>>> GetAll()
    {
        return await _context.Departments.ToListAsync();
    }

    // Read: ek department
    [HttpGet("{id}")]
    public async Task<ActionResult<Department>> GetById(int id)
    {
        var dept = await _context.Departments.FindAsync(id);
        if (dept == null) return NotFound();
        return dept;
    }

    // Create
    [HttpPost]
    public async Task<ActionResult<Department>> Create(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = department.DepartmentId }, department);
    }

    // Update
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Department department)
    {
        if (id != department.DepartmentId) return BadRequest();
        _context.Entry(department).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Delete
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dept = await _context.Departments.FindAsync(id);
        if (dept == null) return NotFound();
        _context.Departments.Remove(dept);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}