using System.Net;
using TaskDoc.Client.ViewModels;
using TaskDoc.Contracts.Projects;

namespace TaskDoc.App.Tests;

public sealed class ProjectsViewModelTests : IDisposable
{
    private readonly TestClient _client = new();

    public void Dispose() => _client.Dispose();

    private static ProjectDto Project(long id, string name, string? description = null) =>
        new(id, name, description, false, 1, "山田 太郎", TestClient.Start, TestClient.Start);

    [Fact]
    public async Task Load_ShowsTheProjects()
    {
        _client.Api.OnJson("GET /api/projects", new[] { Project(1, "A", "1 行目\r\n2 行目"), Project(2, "B") });
        var vm = _client.Get<ProjectsViewModel>();

        await vm.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["A", "B"], vm.Projects.Select(p => p.Name));
        Assert.Equal("1 行目 2 行目", vm.Projects[0].DescriptionLine);
        Assert.Equal("山田 太郎", vm.Projects[0].CreatedByName);
        Assert.False(vm.IsEmpty);
        Assert.False(vm.HasError);
    }

    [Fact]
    public async Task Load_NoProjects_IsEmpty()
    {
        _client.Api.OnJson("GET /api/projects", Array.Empty<ProjectDto>());
        var vm = _client.Get<ProjectsViewModel>();
        Assert.False(vm.IsEmpty); // not known before the first load

        await vm.LoadCommand.ExecuteAsync(null);

        Assert.True(vm.IsEmpty);
    }

    [Fact]
    public async Task Load_KeepsTheSelection()
    {
        _client.Api.OnJson("GET /api/projects", new[] { Project(1, "A"), Project(2, "B") });
        var vm = _client.Get<ProjectsViewModel>();
        await vm.LoadCommand.ExecuteAsync(null);
        vm.SelectedProject = vm.Projects[1];

        await vm.LoadCommand.ExecuteAsync(null);

        Assert.Equal(2, vm.SelectedProject?.Id);
    }

    [Fact]
    public async Task Load_Failure_ShowsTheError()
    {
        _client.Api.On("GET /api/projects", _ => StubApi.Problem(HttpStatusCode.InternalServerError, "サーバーでエラーが発生しました。"));
        var vm = _client.Get<ProjectsViewModel>();

        await vm.LoadCommand.ExecuteAsync(null);

        Assert.True(vm.HasError);
        Assert.Empty(vm.Projects);
    }

    [Fact]
    public void Home_ShowProjects_OpensTheListAndLoadsIt()
    {
        _client.Api.OnJson("GET /api/projects", Array.Empty<ProjectDto>());
        var home = _client.Get<HomeViewModel>();

        home.ShowProjectsCommand.Execute(null);

        Assert.IsType<ProjectsViewModel>(home.CurrentSection);
        Assert.Equal(HomeViewModel.ProjectsRoute, home.CurrentRoute);
        Assert.Equal(1, _client.Api.Count("GET /api/projects"));
    }
}
