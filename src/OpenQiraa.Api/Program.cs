using Scalar.AspNetCore;

namespace OpenQiraa.Api;

public class Program
{
    public static void Main(string[] args)
    {
        // config phase
        var builder = WebApplication.CreateBuilder(args);
        builder
            .Services.AddApplicationServices()
            .AddInfrastructureServices(builder.Configuration)
            .AddApiServices(builder.Configuration);

        // execution phase
        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
