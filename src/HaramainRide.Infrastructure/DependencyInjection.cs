using System.Text;
using HaramainRide.Application.Abstractions;
using HaramainRide.Application.Seo;
using HaramainRide.Infrastructure.Identity;
using HaramainRide.Infrastructure.Persistence;
using HaramainRide.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace HaramainRide.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Set ConnectionStrings:Default or the DATABASE_CONNECTION_STRING environment variable.");
        }

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        var signingKey = config["Jwt:SigningKey"] ?? "";
        if (signingKey.Length < 32)
        {
            throw new InvalidOperationException("Set Jwt:SigningKey to a random string of at least 32 characters, or set JWT_SECRET.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = config["Jwt:Issuer"] ?? "HaramainRide",
                    ValidAudience = config["Jwt:Audience"] ?? "HaramainRide.Client",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });
        services.AddAuthorization();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IPartnerService, PartnerService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IOperationsService, OperationsService>();
        services.AddScoped<IAuditWriter, AuditWriter>();
        services.AddScoped<ISeoContentService, SeoContentService>();
        return services;
    }
}
