
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using MMLib.SwaggerForOcelot.DependencyInjection;
using MMLib.SwaggerForOcelot.Middleware;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5173",
            "https://s-scafe-frontened-zn1b.vercel.app"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// Load Ocelot configuration
builder.Configuration.AddJsonFile(
    "ocelot.json",
    optional: false,
    reloadOnChange: true
);

// Register controllers
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

// Swagger configuration
builder.Services.AddSwaggerForOcelot(
    builder.Configuration
);

// Configure HTTP Client
builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.ConfigureHttpClient(client =>
    {
        client.DefaultRequestVersion = HttpVersion.Version11;
        client.DefaultVersionPolicy =
            HttpVersionPolicy.RequestVersionExact;
    });
});

// Register Ocelot API Gateway
builder.Services.AddOcelot(builder.Configuration);

// Build application
var app = builder.Build();

// Enable CORS
app.UseCors("AllowFrontend");

// Root endpoint
app.MapGet("/", () =>
{
    return Results.Redirect("/swagger");
});

// Swagger UI - enabled in Production also
app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// Ocelot middleware
await app.UseOcelot();

app.Run();
