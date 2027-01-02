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
    public async Task GetBooks_WithLevelFilter_ReturnsOnlyMatchingBooks()
    {
        var publisher = await SeedPublisherAsync("StoryWeaver");
        var beginner = new Book(
            "حكايات جحا",
            "تراث شعبي",
            BookLevel.Beginner,
            publisher.Id,
            null
        );
        var advanced = new Book(
            "رسالة الغفران",
            "أبو العلاء المعري",
            BookLevel.Advanced,
            publisher.Id,
            null
        );
        await _factory.AddAsync(beginner);
        await _factory.AddAsync(advanced);
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/books?level=Beginner");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var books = await response.Content.ReadFromJsonAsync<List<BookSummaryDto>>();
        books.ShouldNotBeNull();
        books.Count.ShouldBe(1);
        books.ShouldContain(b => b.Id == beginner.Id && b.Level == BookLevel.Beginner);
    }

    [Fact]
    public async Task GetBooks_WithInvalidLevel_ReturnsBadRequest()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/books?level=Bogus");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetById_WithExistingBook_ReturnsBookDetails()
    {
        var publisher = new Publisher("Hindawi Foundation", "CC BY 3.0", "مؤلف مجهول");
        await _factory.AddAsync(publisher);
        var book = new Book(
            "مغامرات سندباد",
            "تراث شعبي",
            BookLevel.Intermediate,
            publisher.Id,
            "https://example.org/sindbad.jpg"
        );
        await _factory.AddAsync(book);
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync($"/api/books/{book.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<BookDetailsDto>();
        dto.ShouldNotBeNull();
        dto.Id.ShouldBe(book.Id);
        dto.Title.ShouldBe("مغامرات سندباد");
        dto.Author.ShouldBe("تراث شعبي");
        dto.Level.ShouldBe(BookLevel.Intermediate);
        dto.CoverUrl.ShouldBe("https://example.org/sindbad.jpg");
        dto.PublisherName.ShouldBe("Hindawi Foundation");
        dto.License.ShouldBe("CC BY 3.0");
        dto.OriginalAuthor.ShouldBe("مؤلف مجهول");
    }

    [Fact]
    public async Task GetById_WithUnknownBookId_ReturnsNotFound()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync($"/api/books/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateBook_WithValidData_ReturnsCreatedAndSavesBook()
    {
        var publisher = await SeedPublisherAsync("Dar Al-Maaref");
        var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync(
            "/api/books",
            new
            {
                title = "ألف ليلة وليلة",
                author = "تراث شعبي",
                level = BookLevel.Intermediate,
                publisherId = publisher.Id,
                coverUrl = (string?)null
            }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var saved = await _factory.FirstOrDefaultAsync<Book>(b => b.Title == "ألف ليلة وليلة");
        saved.ShouldNotBeNull();
        saved.Author.ShouldBe("تراث شعبي");
        saved.Level.ShouldBe(BookLevel.Intermediate);
        saved.PublisherId.ShouldBe(publisher.Id);
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.ToString().ShouldContain(saved.Id.ToString());
    }

    [Fact]
    public async Task CreateBook_WithUnknownPublisherId_ReturnsNotFound()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync(
            "/api/books",
            new
            {
                title = "كتاب",
                author = "مؤلف",
                level = BookLevel.Beginner,
                publisherId = Guid.NewGuid(),
                coverUrl = (string?)null
            }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateBook_WithBlankTitle_ReturnsBadRequest()
    {
        var publisher = await SeedPublisherAsync("Al-Maktaba");
        var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync(
            "/api/books",
            new
            {
                title = " ",
                author = "مؤلف",
                level = BookLevel.Beginner,
                publisherId = publisher.Id,
                coverUrl = (string?)null
            }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateBook_WithoutAuthentication_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/books",
            new
            {
                title = "كتاب",
                author = "مؤلف",
                level = BookLevel.Beginner,
                publisherId = Guid.NewGuid(),
                coverUrl = (string?)null
            }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetBooks_WithoutAuthentication_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/books");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
