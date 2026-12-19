
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using MMLib.SwaggerForOcelot.DependencyInjection;
using MMLib.SwaggerForOcelot.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. PORT CONFIGURATION
// ==========================================

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

if (builder.Environment.IsProduction())
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}
else
{
    builder.WebHost.UseUrls($"http://localhost:{port}");
}

// ==========================================
// 2. LOAD ENVIRONMENT-BASED OCELOT CONFIG
// ==========================================

var ocelotConfigFile = builder.Environment.IsProduction()
    ? "ocelot.production.json"
    : "ocelot.json";

builder.Configuration.AddJsonFile(
    ocelotConfigFile,
    optional: false,
    reloadOnChange: true
);

// ==========================================
// 3. SERVICES
// ==========================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ==========================================
// 4. SWAGGER FOR OCELOT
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
// 6. CORS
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
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==========================================
// 7. FORWARDED HEADERS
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
// 8. OCELOT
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
// 11. CORS
// ==========================================

app.UseCors("ReactClient");

// ==========================================
// 12. COMBINED SWAGGER UI
// ==========================================

app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// ==========================================
// 13. CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// 14. OCELOT MIDDLEWARE
// ==========================================

await app.UseOcelot();

// ==========================================
// 15. RUN APPLICATION
// ==========================================

app.Run();