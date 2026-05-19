using BibliotecaPessoal.API.Endpoints;
using BibliotecaPessoal.API.Middlewares;
using BibliotecaPessoal.Core.Interfaces;
using BibliotecaPessoal.Core.Services;
using BibliotecaPessoal.Infrastructure;
using BibliotecaPessoal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ── Infraestrutura e serviços de domínio ──────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=biblioteca.db";

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<IBookService, BookService>();

// ── JSON: serializar enums como string ────────────────────────────────────
builder.Services.ConfigureHttpJsonOptions(opts =>
    opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Necessário para que o ProblemDetails do middleware também use a mesma config
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(opts =>
    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ── OpenAPI / Swagger ─────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Biblioteca Pessoal API",
        Version     = "v1",
        Description = "Personal Library CRUD API — Minimal API / .NET 8"
    }));

// ── CORS ──────────────────────────────────────────────────────────────────
builder.Services.AddCors(opts =>
    opts.AddPolicy("FrontendPolicy", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// ── Migrate + Seed na inicialização ───────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await AppDbContextSeed.SeedAsync(db);
}

// ── Pipeline de middlewares ───────────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();

app.UseCors("FrontendPolicy");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca Pessoal v1"));
}

// ── Endpoints (Minimal API) ───────────────────────────────────────────────
app.MapBookEndpoints();

app.Run();
