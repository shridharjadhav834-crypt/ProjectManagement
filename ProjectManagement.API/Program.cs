

using Microsoft.EntityFrameworkCore;
using ProjectManagement.API.Middleware;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Mapping;
using ProjectManagement.Application.Services;
using ProjectManagement.Infrastructure.Data;

using ProjectManagement.Infrastructure.Repositories;
using ProjectManagement.Infrastructure.UnitOfWork;
using Serilog;
var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/error/error-.log", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error)
    .WriteTo.File("logs/request/request-.log", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information)
    .WriteTo.File("logs/info/info-.log", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information)
    .CreateLogger();

builder.Host.UseSerilog();
//  Add Controllers
builder.Services.AddControllers();

//  Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  Infrastructure (DB + Repository + UnitOfWork)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//  AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

//  Services
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ProjectService>();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
//  Middleware Pipeline
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();