using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StudentAPI.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlServer(
        "Server=.;Database=SchoolManagement;Trusted_Connection=True;TrustServerCertificate=True"));

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapScalarApiReference();
if (app.Environment.IsDevelopment())
{
   
    app.MapOpenApi();
}

// Optional
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();