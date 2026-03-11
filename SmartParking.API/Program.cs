using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// API & Controllers
builder.Services.AddControllers()
    .AddNewtonsoftJson(); // for proper JSON serialization

// Add OpenAPI/Swagger via NSwag
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "SmartParking API";
});

/* CORS configuration for Vue dev server */
builder.Services.AddCors(options =>
{
    options.AddPolicy("VueDevPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Middleware
app.UseRouting();

/* Enable CORS */
app.UseCors("VueDevPolicy");

app.UseOpenApi();      // serve OpenAPI spec

app.MapControllers();

app.Run();