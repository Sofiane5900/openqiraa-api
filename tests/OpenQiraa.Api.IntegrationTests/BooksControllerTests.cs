using System.Net;
using System.Net.Http.Json;
using OpenQiraa.Application.Library.Books.Queries;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Api.IntegrationTests;

public sealed class BooksControllerTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public BooksControllerTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, ApiFactory.TestUserId);
        return client;
    }

    private async Task<Publisher> SeedPublisherAsync(string name)
    {
        var publisher = new Publisher(name, "CC BY 3.0", null);
        await _factory.AddAsync(publisher);

        return publisher;
    }

    [Fact]
    public async Task GetBooks_WithExistingBooks_ReturnsBookList()
    {
        var publisher = await SeedPublisherAsync("Hindawi");
        var book = new Book(
            "كليلة ودمنة",
            "ابن المقفع",
            BookLevel.Intermediate,
            publisher.Id,
            null
        );
        await _factory.AddAsync(book);
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/books");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var books = await response.Content.ReadFromJsonAsync<List<BookSummaryDto>>();
        books.ShouldNotBeNull();
        books.ShouldContain(b =>
            b.Id == book.Id
            && b.Title == "كليلة ودمنة"
            && b.Author == "ابن المقفع"
            && b.Level == BookLevel.Intermediate
            && b.CoverUrl == null
        );
    }

    [Fact]
    public async Task GetBooks_WithoutBooks_ReturnsEmptyList()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/books");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var books = await response.Content.ReadFromJsonAsync<List<BookSummaryDto>>();
        books.ShouldNotBeNull();
        books.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetBooks_WithoutAuthentication_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/books");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
