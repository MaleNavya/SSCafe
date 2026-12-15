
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
// 3. CONTROLLERS AND ENDPOINTS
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
// 11. ROOT URL REDIRECT
// ==========================================

app.MapMethods("/", new[] { "GET", "HEAD" }, async context =>
{
    context.Response.StatusCode = StatusCodes.Status302Found;
    context.Response.Headers.Location = "/swagger";

    await Task.CompletedTask;
});

// ==========================================
// 12. CORS
// ==========================================

app.UseCors("ReactClient");

// ==========================================
// 13. SWAGGER FOR OCELOT UI
// ==========================================

app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// ==========================================
// 14. CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// 15. OCELOT MIDDLEWARE
// ==========================================

await app.UseOcelot();

// ==========================================
// 16. RUN APPLICATION
// ==========================================

app.Run();
