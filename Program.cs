using System.Text;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Scalar.AspNetCore;

using PennyPilotApi.Data;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Services;
using PennyPilotApi.Models;
using PennyPilotApi.Data.Seeders;
using PennyPilotApi.Exceptions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// --- RATE-LIMITING CONFIGURATION ---
builder.Services.AddRateLimiter(options =>
  {
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("fixed", limiter =>
      {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
      });
  });

builder.Services.AddControllers().AddJsonOptions(options =>
{
  options.JsonSerializerOptions.Converters.Add(
    new JsonStringEnumConverter()
  );
});

// Services for controllers
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();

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
  options.UseNpgsql(connectionString);
  options.UseSeeding((context, _) =>
    {
      CurrencySeeder.Seed(
        (AppDbContext)context
      );
    });

  options.UseAsyncSeeding(async (context, _, cancellationToken) =>
    {
      await CurrencySeeder.SeedAsync((AppDbContext)context, cancellationToken);
    }
  );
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
        )
      };
    });

builder.Services.AddAuthorization();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseRateLimiter();
app.UseExceptionHandler();
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/", () =>
{
  return "Penny Pilot API is running";
});

// Run database seeder
using (var scope = app.Services.CreateScope())
{
  var context = scope.ServiceProvider
    .GetRequiredService<AppDbContext>();
  await CurrencySeeder.SeedAsync(context);
}

app.Run();
