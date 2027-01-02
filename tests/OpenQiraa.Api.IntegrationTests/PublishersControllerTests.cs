using System.Net;
using System.Net.Http.Json;
using OpenQiraa.Domain.Entities.Library;

namespace OpenQiraa.Api.IntegrationTests;

public sealed class PublishersControllerTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public PublishersControllerTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, ApiFactory.TestUserId);
        return client;
    }

    [Fact]
    public async Task CreatePublisher_WithValidData_ReturnsCreatedAndSavesPublisher()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync(
            "/api/publishers",
            new
            {
                name = "Dar As-Saqi",
                license = "CC BY-NC 4.0",
                originalAuthor = (string?)null
            }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var saved = await _factory.FirstOrDefaultAsync<Publisher>(p => p.Name == "Dar As-Saqi");
        saved.ShouldNotBeNull();
        saved.License.ShouldBe("CC BY-NC 4.0");
        saved.OriginalAuthor.ShouldBeNull();
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location.ToString().ShouldContain(saved.Id.ToString());
    }

    [Fact]
    public async Task CreatePublisher_WithBlankName_ReturnsBadRequest()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync(
            "/api/publishers",
            new { name = " ", license = "CC BY", originalAuthor = (string?)null }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePublisher_WithoutAuthentication_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/publishers",
            new { name = "Dar", license = "CC BY", originalAuthor = (string?)null }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
