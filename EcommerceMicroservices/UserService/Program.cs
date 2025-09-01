using Microsoft.EntityFrameworkCore;
using Serilog;
using Shared.Infrastructure.Extensions;
using Shared.Infrastructure.Middleware;
using Shared.Infrastructure.Services;
using UserService.Data;
using UserService.Services;

var builder = WebApplication.CreateBuilder(args);

// Agregar esto después de var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        policy =>
        {
            policy.WithOrigins("https://localhost:7000", "http://localhost:7000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Configure Kestrel to use specific ports
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    //serverOptions.ListenLocalhost(5000, listenOptions => listenOptions.UseHttps());
    serverOptions.ListenLocalhost(5001, listenOptions => listenOptions.UseHttps());
});

// Validate JWT configuration early
try
{
    builder.Configuration.ValidateJwtConfiguration();
}
catch (Exception ex)
{
    Console.WriteLine($"Configuration error: {ex.Message}");
    throw;
}

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Serilog for logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/userservice-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Database Context
builder.Services.AddDatabaseContext<UserDbContext>(builder.Configuration, "UserServiceDB");

// JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Application Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();

var app = builder.Build();

app.UseCors("AllowBlazorClient");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Global Exception Handling Middleware
app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Initialize Database
try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<UserDbContext>();
        context.Database.Migrate();
        Console.WriteLine("Database migrated successfully");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Database migration error: {ex.Message}");
}

app.Run();