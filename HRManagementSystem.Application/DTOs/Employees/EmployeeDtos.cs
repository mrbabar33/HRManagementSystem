using System;

namespace HRManagementSystem.Application.DTOs.Employees
{
    // 1. Data frontend ko BHEJNE ke liye (Response DTO)
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty; // FirstName + LastName combine
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateOnly JoiningDate { get; set; }
        public string DepartmentName { get; set; } = string.Empty; // Frontend ko ID ki jagah naam dikhana behtar hai
        public string DesignationName { get; set; } = string.Empty;
    }

    // 2. Data frontend se LENE ke liye (Request/Create DTO)
    public class CreateEmployeeDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateOnly JoiningDate { get; set; }
        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }
        public decimal BasicSalary { get; set; }
    }
}