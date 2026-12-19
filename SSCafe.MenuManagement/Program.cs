
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

using SSCafe.MenuManagement.Infrastructure.Services;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Domain.Interfaces;
using SSCafe.MenuManagement.Infrastructure.Repositories;

using SSCafe.UserManagement.Domain.Interfaces;
using SSCafe.UserManagement.Infrastructure.Data;
using SSCafe.UserManagement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. AWS S3 CONFIGURATION
// ==========================================
var awsRegion = builder.Configuration["AWS:Region"];
var bucketName = builder.Configuration["AWS:BucketName"];

if (string.IsNullOrWhiteSpace(awsRegion))
{
    throw new Exception("AWS Region is missing.");
}

if (string.IsNullOrWhiteSpace(bucketName))
{
    throw new Exception("AWS BucketName is missing.");
}

var region = RegionEndpoint.GetBySystemName(awsRegion);

builder.Services.AddSingleton<IAmazonS3>(
    new AmazonS3Client(region)
);




// ==========================================
// 2. CONTROLLERS AND SWAGGER
// ==========================================

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SSCafe Menu Management API",
        Version = "v1"
    });
});

// ==========================================
// 3. POSTGRESQL DATABASE CONFIGURATION
// ==========================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DefaultConnection is missing from configuration."
    );
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// ==========================================
// 4. CORS CONFIGURATION
// ==========================================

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

// ==========================================
// 5. REGISTER REPOSITORIES
// ==========================================

builder.Services.AddScoped<IMenuRepository, MenuRepository>();

builder.Services.AddScoped<
    IHomeBannerRepository,
    HomeBannerRepository
>();

builder.Services.AddScoped<
    IHeroBanner,
    HeroBannerRepository
>();

builder.Services.AddScoped<
    IReviewRepository,
    ReviewRepository
>();

builder.Services.AddScoped<
    IAboutRepository,
    AboutRepository
>();

builder.Services.AddScoped<
    IAboutFeatureRepository,
    AboutFeatureRepository
>();

builder.Services.AddScoped<
    IBookATableRepository,
    BookATableRepository
>();

// ==========================================
// 6. REGISTER APPLICATION SERVICES
// ==========================================

builder.Services.AddScoped<MenuService>();

builder.Services.AddScoped<HeroBannerService>();

builder.Services.AddScoped<ReviewService>();

builder.Services.AddScoped<AboutService>();

builder.Services.AddScoped<AboutFeatureService>();

builder.Services.AddScoped<BookATableService>();

// ==========================================
// 7. REGISTER FILE STORAGE SERVICE
// ==========================================

builder.Services.AddScoped<
    IFileStorageService,
    S3StorageService
>();

// ==========================================
// 8. BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 9. TEST DATABASE CONNECTION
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
                "PostgreSQL Connected Successfully!"
            );
        }
        else
        {
            Console.WriteLine(
                "PostgreSQL Connection Failed!"
            );
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            "Database Connection Error: " + ex.Message
        );
    }
}

// ==========================================
// 10. SWAGGER CONFIGURATION
// ==========================================

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SSCafe Menu Management API V1"
    );

    options.RoutePrefix = "swagger";
});

// ==========================================
// 11. MIDDLEWARE CONFIGURATION
// ==========================================

app.UseRouting();

app.UseCors("ReactPolicy");

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// 12. ROOT URL
// ==========================================

app.MapGet("/", () =>
    Results.Redirect("/swagger/index.html")
);

// ==========================================
// 13. MAP CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// 14. RUN APPLICATION
// ==========================================

app.Run();
