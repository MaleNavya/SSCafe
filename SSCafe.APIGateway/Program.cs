
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using MMLib.SwaggerForOcelot.DependencyInjection;
using MMLib.SwaggerForOcelot.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// 1. PORT CONFIGURATION

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

if (builder.Environment.IsProduction())
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}
else
{
    builder.WebHost.UseUrls($"http://localhost:{port}");
}

// 2. LOAD OCELOT CONFIGURATION

var ocelotConfigFile = builder.Environment.IsProduction()
    ? "ocelot.production.json"
    : "ocelot.json";

builder.Configuration.AddJsonFile(
    ocelotConfigFile,
    optional: false,
    reloadOnChange: true
);

// 3. SERVICES

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerForOcelot(builder.Configuration);

// 4. HTTP CLIENT

builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.ConfigureHttpClient(client =>
    {
        client.DefaultRequestVersion = HttpVersion.Version11;
        client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact;
    });
});

// 5. CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    {
        policy
            .WithOrigins(
             
                 "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:5197",
                "http://localhost:3000",
               " https://s-scafe-frontened-git-main-navyamale-5043.vercel.app"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 6. FORWARDED HEADERS

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// 7. OCELOT

builder.Services.AddOcelot(builder.Configuration);

// 8. BUILD

var app = builder.Build();

app.UseForwardedHeaders();
app.UseCors("ReactClient");
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.StatusCode = 200;
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync("SSCafe API Gateway is running!");
        return;
    }

    await next();
});

// 9. COMBINED SWAGGER

app.UseSwaggerForOcelotUI(options =>
{
    options.PathToSwaggerGenerator = "/swagger/docs";
});

// 10. CONTROLLERS

app.MapControllers();
app.UseCors("AllowVercel");

// 11. OCELOT MIDDLEWARE

await app.UseOcelot();

// 12. RUN

app.Run();
