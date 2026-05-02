using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SmartTimetableApi.Data;
using SmartTimetableApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI for Scalar
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<ITimetableService, TimetableService>();

var app = builder.Build();

// Middleware
app.UseHttpsRedirection();

app.UseAuthorization();

// OpenAPI JSON
app.MapOpenApi("/openapi/v1.json");

// Scalar UI
app.MapScalarApiReference("/scalar", options =>
{
    options.OpenApiRoutePattern = "/openapi/v1.json";
});

// Controllers
app.MapControllers();

app.Run();