using Scalar.AspNetCore;
using Serilog;

namespace OpenQiraa.Api;

public class Program
{
    public static void Main(string[] args)
    {
        // config phase
        var builder = WebApplication.CreateBuilder(args);
        builder.Host.UseSerilog(
            (context, configuration) => configuration.ReadFrom.Configuration(context.Configuration)
        );
        builder
            .Services.AddApplicationServices()
            .AddInfrastructureServices(builder.Configuration)
            .AddApiServices(builder.Configuration);

        // execution phase
        var app = builder.Build();
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseSerilogRequestLogging();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
