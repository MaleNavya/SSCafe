
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using MMLib.SwaggerForOcelot.DependencyInjection;
using MMLib.SwaggerForOcelot.Middleware;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. PORT CONFIGURATION
// ==========================================

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

builder.WebHost.UseUrls($"http://localhost:{port}");

// ==========================================
// 2. LOAD OCELOT CONFIGURATION
// ==========================================

builder.Configuration.AddJsonFile(
    "ocelot.json",
    optional: false,
    reloadOnChange: true
);

// ==========================================
// 3. CONTROLLERS AND SWAGGER
// ==========================================

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

// ==========================================
// 4. SWAGGER FOR OCELOT CONFIGURATION
// ==========================================

builder.Services.AddSwaggerForOcelot(
    builder.Configuration
);

// ==========================================
// 5. HTTP CLIENT CONFIGURATION
// ==========================================

builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.ConfigureHttpClient(client =>
    {
        client.DefaultRequestVersion = HttpVersion.Version11;

        client.DefaultVersionPolicy =
            HttpVersionPolicy.RequestVersionExact;
    });
});

// ==========================================
// 6. CORS CONFIGURATION
// ==========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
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
// 7. FORWARDED HEADERS CONFIGURATION
// ==========================================

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// ==========================================
// 8. REGISTER OCELOT
// ==========================================

builder.Services.AddOcelot(builder.Configuration);

// ==========================================
// 9. BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 10. FORWARDED HEADERS
// ==========================================

app.UseForwardedHeaders();

// ==========================================
// 11. SWAGGER CONFIGURATION
// ==========================================

app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// ==========================================
// 12. CORS MIDDLEWARE
// ==========================================

app.UseCors("ReactClient");

// ==========================================
// 13. ROOT URL REDIRECT TO SWAGGER
// ==========================================

app.MapGet("/", () =>
    Results.Redirect("/swagger/index.html"));

// ==========================================
// 14. HEALTH CHECK
// ==========================================

app.MapGet("/health", () =>
    Results.Ok(new
    {
        status = "Healthy",
        message = "SSCafé API Gateway is running!"
    }));

// ==========================================
// 15. MAP CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// 16. OCELOT MIDDLEWARE
// ==========================================

await app.UseOcelot();

// ==========================================
// 17. RUN APPLICATION
// ==========================================

app.Run();
