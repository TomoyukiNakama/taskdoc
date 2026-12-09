using System.Net;
using System.Net.Http.Json;
using TaskDoc.Contracts.Projects;

namespace TaskDoc.Api.Tests;

public sealed class ProjectEndpointTests : IAsyncLifetime
{
    private readonly TaskDocApiFactory _api = new();
    private HttpClient _user = null!;
    private long _userId;

    public async ValueTask InitializeAsync()
    {
        _userId = await _api.AddUserAsync("taro");
        _user = _api.CreateClient((await _api.LoginOkAsync("taro")).AccessToken);
    }

    public ValueTask DisposeAsync() => _api.DisposeAsync();

    [Fact]
    public async Task NotSignedIn_IsUnauthorized()
    {
        var response = await _api.CreateClient().PostAsJsonAsync("/api/projects", new CreateProjectRequest("P", null));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_ByOrdinaryUser_IsStoredWithCreator()
    {
        var response = await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest("  新製品開発  ", " 説明です "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = (await response.Content.ReadFromJsonAsync<ProjectDto>())!;
        Assert.Equal("新製品開発", created.Name);
        Assert.Equal("説明です", created.Description);
        Assert.False(created.IsArchived);
        Assert.Equal(_userId, created.CreatedById);
        Assert.Equal("taro さん", created.CreatedByName);
        Assert.Equal(_api.Clock.GetUtcNow(), created.CreatedAt);
        Assert.Equal($"/api/projects/{created.Id}", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Create_BlankDescription_IsStoredAsNull()
    {
        var response = await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest("P", "   "));

        Assert.Null((await response.Content.ReadFromJsonAsync<ProjectDto>())!.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_WithoutName_IsRejected(string name)
    {
        var response = await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest(name, null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("プロジェクト名", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Create_TooLongNameOrDescription_IsRejected()
    {
        var longName = await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest(new string('あ', 101), null));
        var longDescription = await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest("P", new string('あ', 2001)));
        var maxLengths = await _user.PostAsJsonAsync("/api/projects",
            new CreateProjectRequest(new string('あ', 100), new string('あ', 2000)));

        Assert.Equal(HttpStatusCode.BadRequest, longName.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, longDescription.StatusCode);
        Assert.Equal(HttpStatusCode.Created, maxLengths.StatusCode);
    }

    [Fact]
    public async Task List_ReturnsCreatedProjects_OrderedByName()
    {
        await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest("B", null));
        await _user.PostAsJsonAsync("/api/projects", new CreateProjectRequest("A", null));

        var projects = await _user.GetFromJsonAsync<ProjectDto[]>("/api/projects");

        Assert.Equal(["A", "B"], projects!.Select(p => p.Name));
        Assert.All(projects!, p => Assert.Equal("taro さん", p.CreatedByName));
    }
}
