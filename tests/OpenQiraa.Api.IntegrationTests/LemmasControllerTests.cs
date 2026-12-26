using System.Net;
using System.Net.Http.Json;
using OpenQiraa.Application.Vocabulary.Lemmas.Queries;
using OpenQiraa.Domain.Entities;

namespace OpenQiraa.Api.IntegrationTests;

public sealed class LemmasControllerTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public LemmasControllerTests(ApiFactory factory)
    {
        _factory = factory;
    }

    // A client with the test user header: authenticated as ApiFactory.TestUserId.
    private HttpClient CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, ApiFactory.TestUserId);
        return client;
    }

    private async Task<Lemma> SeedLemmaAsync()
    {
        var lemma = new Lemma("سَلَام", "paix", _factory.SeededRoot.Id);
        await _factory.AddAsync(lemma);

        return lemma;
    }

    // PUT /api/lemmas/{id}/definition

    [Fact]
    public async Task UpdateDefinition_WithExistingLemma_ReturnsNoContentAndSavesNewDefinition()
    {
        var lemma = await SeedLemmaAsync();
        var client = CreateAuthenticatedClient();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{lemma.Id}/definition",
            new { lemmaId = lemma.Id, definition = "salut" }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var saved = await _factory.FindAsync<Lemma>(lemma.Id);
        saved.ShouldNotBeNull();
        saved.Definition.ShouldBe("salut");
    }

    [Fact]
    public async Task UpdateDefinition_WithUnknownLemmaId_ReturnsNotFound()
    {
        var client = CreateAuthenticatedClient();
        var unknownId = Guid.NewGuid();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{unknownId}/definition",
            new { lemmaId = unknownId, definition = "salut" }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateDefinition_WithRouteIdDifferentFromBodyLemmaId_ReturnsBadRequest()
    {
        var lemma = await SeedLemmaAsync();
        var client = CreateAuthenticatedClient();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{Guid.NewGuid()}/definition",
            new { lemmaId = lemma.Id, definition = "salut" }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var saved = await _factory.FindAsync<Lemma>(lemma.Id);
        saved.ShouldNotBeNull();
        saved.Definition.ShouldBe("paix");
    }

    // PUT /api/lemmas/{id}/status

    [Fact]
    public async Task UpdateStatus_WithExistingLemma_ReturnsNoContentAndSavesUserLemma()
    {
        var lemma = await SeedLemmaAsync();
        var client = CreateAuthenticatedClient();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{lemma.Id}/status",
            new { lemmaId = lemma.Id, status = LemmaStatus.Learning2 }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var userLemma = await _factory.FirstOrDefaultAsync<UserLemma>(ul =>
            ul.UserId == ApiFactory.TestUserId && ul.LemmaId == lemma.Id
        );
        userLemma.ShouldNotBeNull();
        userLemma.Status.ShouldBe(LemmaStatus.Learning2);
    }

    [Fact]
    public async Task UpdateStatus_WithUnknownLemmaId_ReturnsNotFound()
    {
        var client = CreateAuthenticatedClient();
        var unknownId = Guid.NewGuid();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{unknownId}/status",
            new { lemmaId = unknownId, status = LemmaStatus.Known }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateStatus_WithRouteIdDifferentFromBodyLemmaId_ReturnsBadRequest()
    {
        var lemma = await SeedLemmaAsync();
        var client = CreateAuthenticatedClient();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{Guid.NewGuid()}/status",
            new { lemmaId = lemma.Id, status = LemmaStatus.Known }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var userLemma = await _factory.FirstOrDefaultAsync<UserLemma>(ul =>
            ul.UserId == ApiFactory.TestUserId && ul.LemmaId == lemma.Id
        );
        userLemma.ShouldBeNull();
    }

    // GET /api/lemmas/{id}

    [Fact]
    public async Task GetById_WithExistingLemma_ReturnsLemmaDetails()
    {
        var lemma = await SeedLemmaAsync();
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync($"/api/lemmas/{lemma.Id}");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<LemmaDetailsDto>();
        dto.ShouldNotBeNull();
        dto.Id.ShouldBe(lemma.Id);
        dto.ArabicText.ShouldBe("سَلَام");
        dto.Definition.ShouldBe("paix");
        dto.RootLetters.ShouldBe("سلم");
    }

    [Fact]
    public async Task GetById_WithUnknownLemmaId_ReturnsNotFound()
    {
        var client = CreateAuthenticatedClient();

        var response = await client.GetAsync($"/api/lemmas/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    // Authorization

    [Fact]
    public async Task Endpoints_WithoutAuthentication_ReturnUnauthorized()
    {
        // A client without the test user header is anonymous.
        var client = _factory.CreateClient();

        var getById = await client.GetAsync($"/api/lemmas/{Guid.NewGuid()}");
        var updateDefinition = await client.PutAsJsonAsync(
            $"/api/lemmas/{Guid.NewGuid()}/definition",
            new { lemmaId = Guid.NewGuid(), definition = "salut" }
        );
        var updateStatus = await client.PutAsJsonAsync(
            $"/api/lemmas/{Guid.NewGuid()}/status",
            new { lemmaId = Guid.NewGuid(), status = LemmaStatus.Known }
        );

        getById.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        updateDefinition.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        updateStatus.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    // Body validation

    [Fact]
    public async Task UpdateDefinition_WithNullDefinition_ReturnsBadRequest()
    {
        var lemma = await SeedLemmaAsync();
        var client = CreateAuthenticatedClient();

        var response = await client.PutAsJsonAsync(
            $"/api/lemmas/{lemma.Id}/definition",
            new { lemmaId = lemma.Id, definition = (string?)null }
        );

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
