using HRManagementSystem.Application.Common.Interfaces;
using HRManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRManagementSystem.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Yahan 's' (plural) ka hona zaroori hai taake Interface se match kare
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Designation> Designations { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveType> LeaveTypes { get; set; }
    public DbSet<Payroll> Payrolls { get; set; }
    public DbSet<User> Users { get; set; }

    // Interface ki requirement puri karne ke liye
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Attendance>().ToTable("Attendance");
        modelBuilder.Entity<Payroll>().ToTable("Payroll");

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