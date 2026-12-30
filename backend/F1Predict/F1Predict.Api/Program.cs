using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using F1Predict.Api;
using F1Predict.Api.Authentication;
using F1Predict.Api.BackgroundServices;
using F1Predict.Api.ErrorHandling;
using F1Predict.Application.Interfaces;
using F1Predict.Application.Services;
using F1Predict.Context;
using F1Predict.Contracts.ServiceInterfaces;
using F1Predict.Data;
using F1Predict.Domain.Models;
using F1Predict.Infrastructure.EfCore;
using F1Predict.Infrastructure.EfCore.Repositories;
using F1Predict.Infrastructure.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// EF Core репозитории
builder.Services.AddScoped<IRepository<Constructor>, EfRepository<Constructor>>();
builder.Services.AddScoped<IRepository<Driver>, EfDriverRepository>();
builder.Services.AddScoped<IRepository<DriverResult>, EfDriverResultRepository>();
builder.Services.AddScoped<IRepository<GrandPrix>, EfGrandPrixRepository>();
builder.Services.AddScoped<IRepository<Prediction>, EfPredictionRepository>();
builder.Services.AddScoped<IRepository<Session>, EfSessionRepository>();
builder.Services.AddScoped<IRepository<Title>, EfTitleRepository>();
builder.Services.AddScoped<IRepository<User>, EfUserRepository>();
builder.Services.AddScoped<IRepository<UserInChampionship>, EfUserInChampionshipRepository>();
builder.Services.AddScoped<IRepository<UsersChampionship>, EfUsersChampionshipRepository>();
builder.Services.AddScoped<IRepository<Season>, EfRepository<Season>>();

builder.Services.AddScoped<IConstructorService, ConstructorService>();
builder.Services.AddScoped<IDriverService, DriverService>();
builder.Services.AddScoped<IDriverResultService, DriverResultService>();
builder.Services.AddScoped<IGrandPrixService, GrandPrixService>();
builder.Services.AddScoped<IPredictionService, PredictionService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ITitleService, TitleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserInChampionshipService, UserInChampionshipService>();
builder.Services.AddScoped<IUsersChampionshipService, UsersChampionshipService>();
builder.Services.AddScoped<IScoringService, ScoringService>();

TimeProvider timeProvider =
    builder.Environment.IsDevelopment() &&
    DateTimeOffset.TryParse(builder.Configuration["FakeNow"], out var fakeNow)
        ? new FixedTimeProvider(fakeNow)
        : TimeProvider.System;

builder.Services.AddSingleton(timeProvider);

builder.Services.AddScoped<ISeasonService, SeasonService>();
builder.Services.AddHostedService<SeasonMaintenanceService>();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<TelegramAuthOptions>(builder.Configuration.GetSection("Telegram"));
builder.Services.Configure<VkAuthOptions>(builder.Configuration.GetSection("Vk"));
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection("Auth"));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (Encoding.UTF8.GetByteCount(jwtOptions.Key) < 32)
    throw new InvalidOperationException("Jwt:Key не задан или короче 32 байт. Задайте его через dotnet user-secrets");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
            
            LifetimeValidator = (notBefore, expires, token, parameters) =>
            {
                var now = timeProvider.GetUtcNow().UtcDateTime;
                if (notBefore.HasValue && notBefore.Value > now + parameters.ClockSkew)
                    return false; 
                if (expires.HasValue && expires.Value < now - parameters.ClockSkew)
                    return false;
                return true;
            }
        };
    });

builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddHttpClient<VkAuthClient>(client => client.Timeout = TimeSpan.FromSeconds(10));
builder.Services.AddSingleton<TelegramAuthVerifier>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.AddNpgsqlDbContext<F1PredictDbContext>("Default");

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Database:AutoMigrate"))
{
    using var scope = app.Services.CreateScope();
    var database = scope.ServiceProvider.GetRequiredService<F1PredictDbContext>();
    database.Database.Migrate();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapHealthChecks("/health").AllowAnonymous();

    app.MapHealthChecks("/alive", new HealthCheckOptions
    {
        Predicate = r => r.Tags.Contains("live")
    }).AllowAnonymous();
    
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();