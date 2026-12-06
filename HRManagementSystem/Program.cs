using HRManagementSystem.Application;
using HRManagementSystem.Infrastructure;
using HRManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers aur Swagger add karein
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Database Connection Add Karein
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Infrastructure ki services add karein
builder.Services.AddInfrastructure(builder.Configuration);

// 4. Application (MediatR) ki services add karein
builder.Services.AddApplication();

var app = builder.Build();

// HTTP request pipeline configure karein
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();