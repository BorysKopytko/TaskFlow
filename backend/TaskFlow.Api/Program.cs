using Scalar.AspNetCore;
using System.Text.Json.Serialization;
using TaskFlow.Api.Middleware;
using TaskFlow.Api.Repositories;
using TaskFlow.Api.Services;
using TaskFlow.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));  // "High", а не 2

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.Configure<TaskSettings>(builder.Configuration.GetSection("TaskSettings"));

builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();       // тримає дані між запитами
builder.Services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                 // /openapi/v1.json
    app.MapScalarApiReference();      // /scalar
}

app.UseExceptionHandler();      // першим у pipeline
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();