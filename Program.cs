using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Load the ".env" file
Env.Load();

// Read allowed origins from .env
var origins = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS")
    ?.split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? Array.Empty<string>();

builder.Services.AddCors(options => {
    options.AddPolicy("CorsPolicy", policy => {
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Builder();
app.UseCors("CorsPolicy");

app.MapGet("/api", () => {
    return Results.Ok(new {
        message = "CORS API with ASP.NET!"
    });
});

app.Run();