using System.Threading.RateLimiting;
using habitpalAPI.Controllers;
using habitpalAPI.Data;
using habitpalAPI.Options;
using habitpalAPI.Repositories;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<HabitPalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAuthService, AuthService>();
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
builder.Services.AddScoped<IHabitRepository, HabitRepository>();
builder.Services.AddScoped<IHabitService, HabitService>();
builder.Services.AddScoped<ITodayRepository, TodayRepository>();
builder.Services.AddScoped<ITodayService, TodayService>();
builder.Services.AddScoped<IGoalRepository, GoalRepository>();
builder.Services.AddScoped<IGoalService, GoalService>();

// The API won't start until the login is set up, so it can't be published without one.
builder.Services.AddOptions<LoginOptions>()
    .BindConfiguration(LoginOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<LoginOptions>>((jwt, login) => jwt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = AuthService.TokenIssuer,
        ValidAudience = AuthService.TokenIssuer,
        IssuerSigningKey = AuthService.CreateSigningKey(login.Value.TokenKey)
    });

// Every endpoint needs a login unless it's marked with [AllowAnonymous].
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// Slows down password guessing: 10 login attempts a minute from each address.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(AuthController.LoginRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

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
    app.MapOpenApi().AllowAnonymous();
}
else
{
    // Skipped in development, where the frontend calls the API over http and browsers reject redirected CORS preflights.
    app.UseHttpsRedirection();
}

app.UseCors();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
