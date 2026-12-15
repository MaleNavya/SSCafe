
using Amazon.Extensions.NETCore.Setup;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Domain.Interfaces;
using SSCafe.MenuManagement.Infrastructure.Repositories;
using SSCafe.UserManagement.Application.Services;
using SSCafe.UserManagement.Domain.Interfaces;
using SSCafe.UserManagement.Infrastructure.Data;
using SSCafe.UserManagement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// AWS CONFIGURATION
builder.Services.AddDefaultAWSOptions(
    builder.Configuration.GetAWSOptions()
);

builder.Services.AddAWSService<IAmazonS3>();

// CONTROLLERS
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DATABASE - PostgreSQL
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DefaultConnection is missing from configuration"
    );
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://localhost:5174",
                "http://localhost:3000",
                "https://localhost:3000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// REPOSITORIES
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IHomeBannerRepository, HomeBannerRepository>();
builder.Services.AddScoped<IHeroBanner, HeroBannerRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IAboutRepository, AboutRepository>();
builder.Services.AddScoped<IAboutFeatureRepository, AboutFeatureRepository>();
builder.Services.AddScoped<IBookATableRepository, BookATableRepository>();
builder.Services.AddScoped<IS3Service, S3Service>();

// SERVICES
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<HeroBannerService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<AboutService>();
builder.Services.AddScoped<AboutFeatureService>();
builder.Services.AddScoped<BookATableService>();

var app = builder.Build();

// DATABASE CHECK
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    Console.WriteLine("AppDbContext resolved successfully!");
}

// SWAGGER - ENABLED IN DEVELOPMENT AND PRODUCTION
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "SSCafe MenuManagement API V1");
    options.RoutePrefix = "swagger";
});

app.UseRouting();

app.UseCors("ReactPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
