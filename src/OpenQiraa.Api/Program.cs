using OpenQiraa.Application.Vocabulary.Lemmas.Queries.GetLemmaDetails;
using Scalar.AspNetCore;

namespace OpenQiraa.Api;

public class Program
{
    public static void Main(string[] args)
    {
        // config phase
        var builder = WebApplication.CreateBuilder(args);
        // Add services to the container
        builder.Services.AddScoped<GetLemmaDetailsHandler>();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        // execution phase
        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.MapControllers();
        app.Run();
    }
}
