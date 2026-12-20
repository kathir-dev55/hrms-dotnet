using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Win32;
using System.Text;
using WebApi.Authorization;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;
using WebApi.Services;

namespace WebApi.Configurations;

/// <summary>
/// Central place to wire up the DI container. Keeps Program.cs a short,
/// readable pipeline instead of a growing list of AddScoped calls.
/// </summary>
public static class DependencyInjectionConfiguration
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        // A fixed ServerVersion (rather than ServerVersion.AutoDetect) avoids requiring
        // a live MySQL connection just to configure EF Core — AutoDetect connects to the
        // server at startup/design-time, which breaks `dotnet ef migrations add` and app
        // startup whenever the database isn't reachable yet. Bump this when upgrading MySQL.
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IUnitRepository, UnitRepository>();
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IHealthService, HealthService>();
        services.AddScoped<IDatabaseHealthCheckService, DatabaseHealthCheckService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IUnitService, UnitService>();
        return services;
    }

    public static IServiceCollection AddValidation(this IServiceCollection services)
    {
//        AddValidatorsFromAssemblyContaining<Program>() automatically scans the assembly containing the Program class and registers all FluentValidation validator classes found there."

//Easy memory trick:

//Program = Where to search.

//Assembly = The compiled project to search.

//Validators = What to find and register.
        services.AddValidatorsFromAssemblyContaining<Program>();
        return services;
    }

    /// <summary>
    /// Configures JWT Bearer authentication against the existing Users table.
    /// Tokens are issued manually by ITokenService — no ASP.NET Identity
    /// tables are used.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettingsSection = configuration.GetSection(JwtSettings.SectionName);
        var jwtSettings = jwtSettingsSection.Get<JwtSettings>()
            ?? throw new InvalidOperationException("Jwt configuration section was not found.");

        services.Configure<JwtSettings>(jwtSettingsSection);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

        return services;
    }

    /// <summary>
    /// Registers ASP.NET Core's authorization system and this app's
    /// policies. RoleClaimsTransformer must be registered here too, because
    /// it is what turns the JWT's raw "RoleId" claim into the ClaimTypes.Role
    /// claim that RequireRole (used by the policies below) understands.
    /// </summary>
    public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
    {
        services.AddScoped<IClaimsTransformation, RoleClaimsTransformer>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyNames.AdminOnly, policyBuilder =>
            {
                policyBuilder.RequireRole(RoleNames.Admin);
            });
        });

        return services;
    }
//     AddAppAuthorization
//         ↓
// "Define the rules"

// RoleClaimsTransformer
//         ↓
// "Prepare the user's role claim"

// RequireRole
//         ↓
// "Check the user's role claim"
}
