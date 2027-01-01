using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenQiraa.Api.Auth;
using OpenQiraa.Api.Authorization;
using OpenQiraa.Api.ExceptionHandling;
using OpenQiraa.Application.Common.Interfaces;
using OpenQiraa.Application.Vocabulary.Progress;
using OpenQiraa.Infrastructure.Jobs;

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
        services.TryAddSingleton(TimeProvider.System);
        services.AddHostedService<DailyVocabularyProgressJob>();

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
