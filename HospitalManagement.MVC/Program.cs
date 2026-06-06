using HospitalManagement.BLL.Services;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.DAL.Context;
using HospitalManagement.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IHospitalService, HospitalRepository>();
builder.Services.AddScoped<IDepartmentService, DepartmentRepository>();
builder.Services.AddScoped<IDoctorService, DoctorRepository>();

builder.Services.AddScoped<HospitalService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<DoctorService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hospital}/{action=Index}/{id?}");

app.Run();
