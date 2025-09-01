using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // Validar configuración primero
            configuration.ValidateJwtConfiguration();

            var secretKey = configuration["Jwt:SecretKey"]!;
            var issuer = configuration["Jwt:Issuer"]!;
            var audience = configuration["Jwt:Audience"]!;

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey)),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        Console.WriteLine("Token validated successfully");
                        return Task.CompletedTask;
                    }
                };
            });

            services.AddScoped<IJwtService, JwtService>();

            return services;
        }

        public static IServiceCollection AddDatabaseContext<TContext>(this IServiceCollection services, IConfiguration configuration, string connectionStringName)
            where TContext : DbContext
        {
            var connectionString = configuration.GetConnectionString(connectionStringName);
            services.AddDbContext<TContext>(options =>
                options.UseSqlServer(connectionString,
                    sqlOptions => sqlOptions.MigrationsAssembly(typeof(TContext).Assembly.FullName)));

            return services;
        }

        public static void ValidateJwtConfiguration(this IConfiguration configuration)
        {
            var secretKey = configuration["Jwt:SecretKey"];
            var issuer = configuration["Jwt:Issuer"];
            var audience = configuration["Jwt:Audience"];

            if (string.IsNullOrEmpty(secretKey))
                throw new ArgumentNullException("Jwt:SecretKey", "JWT Secret Key is required in appsettings.json");

            if (string.IsNullOrEmpty(issuer))
                throw new ArgumentNullException("Jwt:Issuer", "JWT Issuer is required in appsettings.json");

            if (string.IsNullOrEmpty(audience))
                throw new ArgumentNullException("Jwt:Audience", "JWT Audience is required in appsettings.json");

            if (secretKey.Length < 32)
                throw new ArgumentException("JWT Secret Key must be at least 32 characters long");
        }
    }
}
