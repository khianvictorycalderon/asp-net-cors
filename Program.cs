using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Load the ".env" file
Env.Load();

// Read allowed origins from .env
var origins = Environment.GetEnvironmenVariable("ALLOWED_ORIGINS")
    ?.split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? Array.Empty<string>();