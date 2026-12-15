
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Application.Services;
using SSCafe.UserManagement.Infrastructure.Data;
using SSCafe.UserManagement.Infrastructure.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONTROLLERS AND SWAGGER
// ==========================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==========================================
// 2. POSTGRESQL DATABASE CONFIGURATION
// ==========================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DefaultConnection is missing from configuration.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ==========================================
// 3. REGISTER REPOSITORIES
// ==========================================

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();

// ==========================================
// 4. REGISTER APPLICATION SERVICES
// ==========================================

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<UserRoleService>();
builder.Services.AddScoped<AuthService>();

// ==========================================
// 5. CORS CONFIGURATION
// ==========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:5197",
                "http://localhost:3000"

            // Add deployed React frontend URL here
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==========================================
// 6. JWT AUTHENTICATION CONFIGURATION
// ==========================================

var jwtSettings = builder.Configuration.GetSection("Jwt");

var jwtKey = jwtSettings["Key"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    string.IsNullOrWhiteSpace(issuer) ||
    string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException(
        "JWT Key, Issuer or Audience is missing from configuration.");
}

// Convert JWT key into bytes
var key = Encoding.UTF8.GetBytes(jwtKey);

// Validate signing key length
if (key.Length < 32)
{
    throw new InvalidOperationException(
        "JWT Key must contain at least 32 bytes.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = issuer,
            ValidAudience = audience,

            IssuerSigningKey =
                new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        };
});

// ==========================================
// 7. AUTHORIZATION
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// 8. BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 9. TEST POSTGRESQL DATABASE CONNECTION
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    try
    {
        var connected = await db.Database.CanConnectAsync();

        if (connected)
        {
            Console.WriteLine(
                "PostgreSQL Connected Successfully!");
        }
        else
        {
            Console.WriteLine(
                "PostgreSQL Connection Failed!");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            "Database Connection Error: " + ex.Message);
    }
}

// ==========================================
// 10. SWAGGER CONFIGURATION
// ==========================================

// Enable Swagger in Development and Production
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SSCafé User Management API V1");

    options.RoutePrefix = "swagger";
});

// ==========================================
// 11. MIDDLEWARE CONFIGURATION
// ==========================================

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("ReactPolicy");

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// 12. ROOT URL REDIRECT TO SWAGGER
// ==========================================

app.MapGet("/", () =>
    Results.Redirect("/swagger/index.html"));

// ==========================================
// 13. HEALTH CHECK
// ==========================================

app.MapGet("/health", () =>
    Results.Ok(new
    {
        status = "Healthy",
        message = "SSCafé User Management API is running!"
    }));

// ==========================================
// 14. MAP CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// 15. RUN APPLICATION
// ==========================================

app.Run();
