using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Scalar.AspNetCore;

using PennyPilotApi.Data;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Services;
using PennyPilotApi.Models;
using PennyPilotApi.Data.Seeders;
using PennyPilotApi.Exceptions;
using PennyPilotApi.Extensions;
using System.Security.Claims;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.DTOs.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// --- RATE-LIMITING CONFIGURATION ---
builder.Services.AddRateLimiter(options =>
  {
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter = PartitionedRateLimiter
      .Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
          partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
          factory: _ => new FixedWindowRateLimiterOptions
          {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
          }
        ));

    options.AddPolicy("LoginPolicy", ctx =>
      RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
          PermitLimit = 5,
          Window = TimeSpan.FromMinutes(1),
          QueueLimit = 0,
          AutoReplenishment = true
        }
      ));

    options.AddPolicy("RegisterPolicy", ctx =>
      RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
          PermitLimit = 3,
          Window = TimeSpan.FromMinutes(1),
          QueueLimit = 0,
          AutoReplenishment = true
        }
      ));

  options.AddPolicy("RefreshTokenPolicy", ctx =>
    RateLimitPartition.GetFixedWindowLimiter(
      partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
          PermitLimit = 10,
          Window = TimeSpan.FromMinutes(1),
          QueueLimit = 0,
          AutoReplenishment = true
        }
      ));

    options.AddPolicy("SensitivePolicy", ctx =>
      RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
          PermitLimit = 20,
          Window = TimeSpan.FromMinutes(1),
          QueueLimit = 0,
          AutoReplenishment = true
        }
      ));
  });

builder.Services.AddControllers().AddJsonOptions(options =>
{
  options.JsonSerializerOptions.Converters.Add(
    new JsonStringEnumConverter(allowIntegerValues: false)
  );
});

builder.Services.AddProblemDetails();

// Services for controllers
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Register all service for controllers
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ITransferService, TransferService>();

// Database seeders 
builder.Services.AddScoped<IDatabaseSeeder, AdminUserSeeder>();
builder.Services.AddScoped<IDatabaseSeeder, CurrencySeeder>();
builder.Services.AddScoped<IDatabaseSeeder, CategorySeeder>();
builder.Services.AddScoped<DatabaseSeeder>();

// --- DATABASE CONFIGURATION ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
  throw new InvalidOperationException(
    "Database connection string 'DefaultConnection' was not found."
  );
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
  options.UseNpgsql(connectionString.ToNpgsqlConnectionString());
});

// --- JWT TOKEN CONFIGURATION ---
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing");
builder.Services
  .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
    {
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
          Encoding.UTF8.GetBytes(jwtKey)
        ),
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.FromMinutes(1)
      };
    });

builder.Services.Configure<JwtSettings>(
  builder.Configuration.GetSection("Jwt")
);

// Configure X-Forward-For header to get client's actual IP
builder.Services.Configure<ForwardedHeadersOptions>(options =>
  {
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
  });

// Configure CORS for client apps
const string CorsPolicy = "FrontendPolicy";
builder.Services.AddCors(options =>
  {
    options.AddPolicy(CorsPolicy, policy =>
      {
        policy
          .WithOrigins(
            "http://localhost:5173",
            "http://localhost:3000")
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials();
      });
  });

builder.Services.AddAuthorization();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.MapScalarApiReference();
  app.UseHttpsRedirection();
}
else
{
  app.UseExceptionHandler();
  app.UseHsts();
}

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();

app.MapGet("/", () =>
{
  return "Penny Pilot API is running";
});

// Run database seeder
using (var scope = app.Services.CreateScope())
{
  var seeder = scope.ServiceProvider
    .GetRequiredService<DatabaseSeeder>();
  await seeder.SeedAsync();
}

app.MapHealthChecks("/health");

app.Run();
