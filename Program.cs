using System.Text.Json.Serialization;
using BodyLab.Services;
using BodyLab.Services.Interfaces;


var builder = WebApplication.CreateBuilder(args);


// Controllers

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Permite converter strings para enums
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// Swagger

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "BodyLab API",
        Version = "v1",
        Description = "API para planejamento alimentar baseado em evidência científica"
    });
});

// CORS - permitir frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:8080", "http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<ICalculadoraNutricionalService, CalculadoraNutricionalService>();
builder.Services.AddScoped<IGeradorDietaService, GeradorDietaService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
