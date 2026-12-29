using habitpalAPI.Data;
using habitpalAPI.Repositories;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services;
using habitpalAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<HabitPalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAiRepository, AiRepository>();
builder.Services.AddScoped<IAiService, AiService>();
builder.Services.AddScoped<IModelingRepository, ModelingRepository>();
builder.Services.AddScoped<IModelingService, ModelingService>();
builder.Services.AddScoped<IBasketballRepository, BasketballRepository>();
builder.Services.AddScoped<IBasketballService, BasketballService>();
builder.Services.AddScoped<ISpiritualRepository, SpiritualRepository>();
builder.Services.AddScoped<ISpiritualService, SpiritualService>();
builder.Services.AddScoped<IReadingRepository, ReadingRepository>();
builder.Services.AddScoped<IReadingService, ReadingService>();

// Let the frontend call the API from the browser.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // Skipped in development, where the frontend calls the API over http and browsers reject redirected CORS preflights.
    app.UseHttpsRedirection();
}

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
