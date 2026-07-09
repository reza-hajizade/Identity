using Identity.Data;
using Identity.Model;
using Identity.Options;
using Identity.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(
   this IServiceCollection services,
   IConfiguration configuration)
    {

        services.Configure<SeedDataOptions>(
                configuration.GetSection("SeedData"));

        services.AddDbContext<IdentityAppDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("IdentityDb"));
        });

        services.AddHealthChecks()
            .AddDbContextCheck<IdentityAppDbContext>("identity-database");

        services
            .AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<IdentityAppDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IdentitySeedData>();
     
        return services;
    }
}
