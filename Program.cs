using MIDTERM_Q3.Data;
using MIDTERM_Q3.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=midtermQ3.db"));

var app = builder.Build();

app.UseMiddleware<AuthMiddleware>();

app.MapControllers();

app.MapGet("/", () => "API is running!");

app.Run();
