
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. RENDER PORT CONFIGURATION
// ==========================================

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";

builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// ==========================================
// 2. CONTROLLERS
// ==========================================

builder.Services.AddControllers();

// ==========================================
// 3. OCELOT CONFIGURATION
// ==========================================

builder.Configuration.AddJsonFile(
    "ocelot.json",
    optional: false,
    reloadOnChange: true
);

// ==========================================
// 4. SWAGGER CONFIGURATION
// ==========================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerForOcelot(
    builder.Configuration
);

// ==========================================
// 5. HTTP CLIENT CONFIGURATION
// ==========================================

builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.ConfigurePrimaryHttpMessageHandler(() =>
        new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = null
        });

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
// 11. CORS
// ==========================================

app.UseCors("ReactClient");

// ==========================================
// 12. SWAGGER UI FOR OCELOT
// ==========================================

app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// ==========================================
// 13. HTTPS REDIRECTION
// ==========================================

// Render terminates HTTPS at its proxy.
// Avoid forcing HTTPS inside the container.

// ==========================================
// 14. AUTHORIZATION
// ==========================================

app.UseAuthorization();

// ==========================================
// 15. CONTROLLERS
// ==========================================

app.MapControllers();

// ==========================================
// 16. ROOT URL REDIRECT TO SWAGGER
// ==========================================

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" &&
        HttpMethods.IsGet(context.Request.Method))
    {
        context.Response.Redirect("/swagger");
        return;
    }

    await next();
});

// ==========================================
// 17. OCELOT MIDDLEWARE
// OCELOT MUST BE LAST
// ==========================================

await app.UseOcelot();

// ==========================================
// 18. RUN APPLICATION
// ==========================================

app.Run();
