using Microsoft.AspNetCore.Authentication.JwtBearer;
using OpenQiraa.Api.Auth;
using OpenQiraa.Api.Authorization;
using OpenQiraa.Api.ExceptionHandling;
using OpenQiraa.Application.Common;
using OpenQiraa.Application.Common.Interfaces;

namespace OpenQiraa.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddControllers();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddOpenApi();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = $"https://{configuration["Auth:Domain"]}/";
                options.Audience = configuration["Auth:Audience"];
                options.MapInboundClaims = false;
            });

        services
            .AddAuthorizationBuilder()
            .AddPolicy(Policies.CanWriteDefinitions, policy =>
                policy.RequireAuthenticatedUser().RequireClaim("permissions", "write:definitions")
            );

        return services;
    }
}
