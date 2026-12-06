using HRManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRManagementSystem.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Attendance> Attendance => Set<Attendance>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Designation> Designations => Set<Designation>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<Payroll> Payrolls => Set<Payroll>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attendance>().ToTable("Attendance");
        modelBuilder.Entity<Payroll>().ToTable("Payroll");

        // NetSalary SQL Server khud calculate karta hai
        modelBuilder.Entity<Payroll>()
            .Property(p => p.NetSalary)
            .HasComputedColumnSql("([BasicSalary]+[Allowances])-[Deductions]");

        modelBuilder.Entity<Employee>()
            .Property(e => e.BasicSalary).HasPrecision(12, 2);

        modelBuilder.Entity<Payroll>().Property(p => p.BasicSalary).HasPrecision(18, 2);
        modelBuilder.Entity<Payroll>().Property(p => p.Allowances).HasPrecision(18, 2);
        modelBuilder.Entity<Payroll>().Property(p => p.Deductions).HasPrecision(18, 2);
        modelBuilder.Entity<Payroll>().Property(p => p.NetSalary).HasPrecision(18, 2);
    }
}