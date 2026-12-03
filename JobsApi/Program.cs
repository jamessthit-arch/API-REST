using JobsApi.Data;
using JobsApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Registrar la base de datos y el repositorio
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<JobRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapControllers();

app.Run();