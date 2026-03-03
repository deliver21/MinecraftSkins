using Microsoft.Extensions.Diagnostics.HealthChecks;
using MinecraftSkins.Api.Middleware;
using MinecraftSkins.Infrastructure;
using MinecraftSkins.Infrastructure.Persistence;
using MinecraftSkins.Services.Interfaces;
using MinecraftSkins.Services.Services;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MinecraftSkins.Api.Health;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure (DbContext, repositories, rate client, cache)
builder.Services.AddInfrastructure(builder.Configuration);

//Services
builder.Services.AddScoped<IPriceCalculator, StandardPriceCalculator>();
builder.Services.AddScoped<SkinService>();
builder.Services.AddScoped<PurchaseService>();

// ProblemDetails
builder.Services.AddProblemDetails();

//HealthChecks Registration
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>(); 

var app = builder.Build();

app.UseExceptionHandler();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Apply migrations automatically
await DbInitializer.InitializeAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
