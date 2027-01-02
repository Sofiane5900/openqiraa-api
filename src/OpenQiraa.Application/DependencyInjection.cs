using OpenQiraa.Application.Library.Books.Commands.CreateBook;
using OpenQiraa.Application.Library.Books.Queries.GetBookById;
using OpenQiraa.Application.Library.Books.Queries.GetBooks;
using OpenQiraa.Application.Library.Publishers.Commands.CreatePublisher;
using OpenQiraa.Application.Vocabulary.Lemmas.Commands;
using OpenQiraa.Application.Vocabulary.Lemmas.Commands.UpdateLemmaStatus;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries.GetLemmaDetails;
using OpenQiraa.Application.Vocabulary.Progress;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<GetLemmaDetailsHandler>();
        services.AddScoped<GetBooksHandler>();
        services.AddScoped<GetBookByIdHandler>();
        services.AddScoped<UpdateLemmaDefinitionHandler>();
        services.AddScoped<UpdateLemmaStatusHandler>();
        services.AddScoped<CreateDailyVocabularyProgressHandler>();
        services.AddScoped<CreateBookHandler>();
        services.AddScoped<CreatePublisherHandler>();

        return services;
    }
}
