using Claims.API.Diagnostics;
using Claims.API.Interfaces;
using Claims.API.Services;
using Claims.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Dependency injection
builder.Services.AddScoped<IClaimService, ClaimService>();
builder.Services.AddSingleton<SingletonService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddTransient<TransientService>();

//adding connection of the database
var connectionString = builder.Configuration.GetConnectionString("ClaimsDb")
                        ?? throw new InvalidOperationException("Connection string 'ClaimsDb' not found.");

builder.Services.AddDbContext<ClaimDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
