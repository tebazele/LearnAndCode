using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TaskFlowAPI.Data;
using TaskFlowAPI.Extensions;
using TaskFlowAPI.Repositories;
using TaskFlowAPI.Repositories.Interfaces;
using TaskFlowAPI.Services.Interfaces;
using TaskFlowAPI.Services.Tasks;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository Layer (Week 6)
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Service Layer (Week 7)
builder.Services.AddScoped<ITaskService, TaskService>();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression();

// TODO Week 9: Register TaskMapper and validators once extracted
// TODO Week 10: Register task filter strategies and composite filter

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseTaskFlowExceptionHandler();
app.UseSerilogRequestLogging();
app.UseResponseCompression();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
