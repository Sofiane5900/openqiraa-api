using System.Linq.Expressions;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenQiraa.Domain.Entities;
using OpenQiraa.Infrastructure.Data;
using Testcontainers.MsSql;

namespace OpenQiraa.Api.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string TestUserId = "integration-test-user";

    /// <summary>
    /// A root seeded once for the whole fixture, for tests that need a lemma
    /// (roots have a unique index on their letters).
    /// </summary>
    public Root SeededRoot { get; private set; } = null!;

    private readonly MsSqlContainer _container = new MsSqlBuilder(
        "mcr.microsoft.com/mssql/server:2022-latest"
    ).Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // The app resolves the connection string at startup: point it at the test container.
        builder.UseSetting("ConnectionStrings:Database", _container.GetConnectionString());

        builder.ConfigureTestServices(services =>
        {
            // Replace Auth0 JWT authentication with a scheme that always signs in the test
            // user, so the [Authorize] endpoints are reachable without a real token.
            services
                .AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName,
                    _ => { }
                );
        });
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        // Build the database schema once for the whole fixture.
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        SeededRoot = new Root("سلم");
        db.Add(SeededRoot);
        await db.SaveChangesAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _container.DisposeAsync();
    }

    // Each helper uses its own scope so tests never read EF Core's in-memory cache.
    public async Task AddAsync<T>(T entity)
        where T : class
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Add(entity);
        await db.SaveChangesAsync();
    }

    public async Task<T?> FindAsync<T>(params object[] keys)
        where T : class
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.FindAsync<T>(keys);
    }

    public async Task<T?> FirstOrDefaultAsync<T>(Expression<Func<T, bool>> predicate)
        where T : class
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.Set<T>().FirstOrDefaultAsync(predicate);
    }
}

/// <summary>
/// Stands in for the Auth0 JWT bearer scheme used in production.
/// A request carrying the <see cref="UserIdHeader"/> header is authenticated as that
/// user (claim "sub"); a request without it stays anonymous, so [Authorize] endpoints
/// return 401 just like a request without a valid token.
/// </summary>
internal sealed class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "TestScheme";
    public const string UserIdHeader = "X-Test-User";

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder
    )
        : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(UserIdHeader, out var userId))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim("sub", userId.ToString()),
            // Satisfies the CanWriteDefinitions policy, like an Auth0 token with the permission.
            new Claim("permissions", "write:definitions"),
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
