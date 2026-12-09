using System.Net;
using TaskDoc.Client.Services;
using TaskDoc.Client.ViewModels;
using TaskDoc.Contracts.Projects;

namespace TaskDoc.App.Tests;

public sealed class ProjectEditorTests : IDisposable
{
    private readonly TestClient _client = new();
    private readonly List<ProjectDto> _saved = [];
    private int _closed;

    public void Dispose() => _client.Dispose();

    private ProjectEditorViewModel CreateEditor() => new(
        _client.Get<ITaskDocApi>(),
        onSaved: saved =>
        {
            _saved.Add(saved);
            return Task.CompletedTask;
        },
        onClosed: () => _closed++);

    [Fact]
    public void Save_IsDisabledUntilANameIsEntered()
    {
        var editor = CreateEditor();
        Assert.False(editor.SaveCommand.CanExecute(null));

        editor.Name = "   ";
        Assert.False(editor.SaveCommand.CanExecute(null));

        editor.Name = "新製品開発";
        Assert.True(editor.SaveCommand.CanExecute(null));
    }

    [Fact]
    public async Task Save_SendsTrimmedInput_AndReportsTheCreatedProject()
    {
        var created = new ProjectDto(7, "新製品開発", null, false, 1, "山田 太郎", TestClient.Start, TestClient.Start);
        _client.Api.On("POST /api/projects", _ => StubApi.Json(HttpStatusCode.Created, created));
        var editor = CreateEditor();
        editor.Name = "  新製品開発 ";
        editor.Description = "  ";

        await editor.SaveCommand.ExecuteAsync(null);

        Assert.Equal(created, Assert.Single(_saved));
        Assert.Equal("""{"name":"新製品開発","description":null}""",
            System.Text.RegularExpressions.Regex.Unescape(Assert.Single(_client.Api.Bodies).Body));
        Assert.False(editor.HasError);
    }

    [Fact]
    public async Task Save_ShowsTheApiError_AndStaysOpen()
    {
        _client.Api.On("POST /api/projects", _ => StubApi.Problem(HttpStatusCode.BadRequest, "プロジェクト名は 1〜100 文字で入力してください。"));
        var editor = CreateEditor();
        editor.Name = "P";

        await editor.SaveCommand.ExecuteAsync(null);

        Assert.Equal("プロジェクト名は 1〜100 文字で入力してください。", editor.ErrorMessage);
        Assert.Empty(_saved);
        Assert.Equal(0, _closed);
    }

    [Fact]
    public void Cancel_ClosesTheDialog()
    {
        CreateEditor().CancelCommand.Execute(null);

        Assert.Equal(1, _closed);
    }
}
