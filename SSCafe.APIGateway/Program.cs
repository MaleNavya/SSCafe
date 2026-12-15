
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
// 9. BUILD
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
// 12. HANDLE ROOT REQUEST BEFORE OCELOT
// ==========================================

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.StatusCode = StatusCodes.Status200OK;

        if (HttpMethods.IsGet(context.Request.Method))
        {
            await context.Response.WriteAsync(
                "SSCafé API Gateway is running!"
            );
        }

        return;
    }

    if (context.Request.Path == "/health")
    {
        context.Response.StatusCode = StatusCodes.Status200OK;

        if (HttpMethods.IsGet(context.Request.Method))
        {
            await context.Response.WriteAsJsonAsync(new
            {
                status = "Healthy",
                message = "SSCafé API Gateway is running!"
            });
        }

        return;
    }

    await next();
});

// ==========================================
// 13. SWAGGER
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
// 16. RUN
// ==========================================

app.Run();
