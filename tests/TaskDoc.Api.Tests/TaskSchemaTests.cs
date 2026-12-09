using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using TaskDoc.Api.Data;

namespace TaskDoc.Api.Tests;

/// <summary>The rules that 0003_Projects_Tasks.sql enforces in the database itself.</summary>
public sealed class TaskSchemaTests : IAsyncLifetime
{
    private const string Now = "2026-01-01T00:00:00Z";

    private readonly string _path = Path.Combine(Path.GetTempPath(), $"taskdoc-schema-{Guid.NewGuid():N}.db");
    private SqliteConnection _db = null!;

    public async ValueTask InitializeAsync()
    {
        var connectionString = $"Data Source={_path}";
        DatabaseMigrator.Migrate(connectionString, NullLogger.Instance);
        _db = (SqliteConnection)await new SqliteConnectionFactory(connectionString).OpenAsync();

        await _db.ExecuteAsync(
            """
            INSERT INTO Users (Id, UserName, DisplayName, AuthType, PasswordHash, CreatedAt, UpdatedAt)
            VALUES (1, 'u', 'U', 'Local', 'x', @Now, @Now);
            INSERT INTO Projects (Id, Name, CreatedById, CreatedAt, UpdatedAt) VALUES (1, 'P1', 1, @Now, @Now);
            INSERT INTO Projects (Id, Name, CreatedById, CreatedAt, UpdatedAt) VALUES (2, 'P2', 1, @Now, @Now);
            """,
            new { Now });
    }

    public async ValueTask DisposeAsync()
    {
        await _db.DisposeAsync();
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
    }

    private Task<long> AddTaskAsync(long? projectId, long? parentTaskId = null) =>
        _db.ExecuteScalarAsync<long>(
            """
            INSERT INTO Tasks (ProjectId, ParentTaskId, Title, CreatedById, CreatedAt, UpdatedAt)
            VALUES (@projectId, @parentTaskId, 'T', 1, @Now, @Now)
            RETURNING Id;
            """,
            new { projectId, parentTaskId, Now });

    private Task<long?> ProjectOfAsync(long taskId) =>
        _db.ExecuteScalarAsync<long?>("SELECT ProjectId FROM Tasks WHERE Id = @taskId", new { taskId });

    [Fact]
    public async Task Subtask_InSameProjectAsParent_IsAccepted()
    {
        var task = await AddTaskAsync(1);
        var subtask = await AddTaskAsync(1, task);

        Assert.Equal(1, await ProjectOfAsync(subtask));
    }

    [Fact]
    public async Task Subtask_OfPersonalTask_IsAccepted()
    {
        var task = await AddTaskAsync(null);
        var subtask = await AddTaskAsync(null, task);

        Assert.Null(await ProjectOfAsync(subtask));
    }

    [Theory]
    [InlineData(1L, 2L)]
    [InlineData(1L, null)]
    [InlineData(null, 1L)]
    public async Task Subtask_InDifferentProject_IsRejected(long? parentProject, long? subtaskProject)
    {
        var task = await AddTaskAsync(parentProject);

        var error = await Assert.ThrowsAsync<SqliteException>(() => AddTaskAsync(subtaskProject, task));

        Assert.Contains("same project", error.Message);
    }

    [Fact]
    public async Task Subtask_OfSubtask_IsRejected()
    {
        var task = await AddTaskAsync(1);
        var subtask = await AddTaskAsync(1, task);

        var error = await Assert.ThrowsAsync<SqliteException>(() => AddTaskAsync(1, subtask));

        Assert.Contains("cannot have subtasks", error.Message);
    }

    [Fact]
    public async Task TaskWithSubtasks_CannotBecomeSubtask()
    {
        var task = await AddTaskAsync(1);
        await AddTaskAsync(1, task);
        var other = await AddTaskAsync(1);

        var error = await Assert.ThrowsAsync<SqliteException>(() =>
            _db.ExecuteAsync("UPDATE Tasks SET ParentTaskId = @other WHERE Id = @task", new { other, task }));

        Assert.Contains("cannot have subtasks", error.Message);
    }

    [Fact]
    public async Task Subtask_CannotChangeProjectOnItsOwn()
    {
        var task = await AddTaskAsync(1);
        var subtask = await AddTaskAsync(1, task);

        var error = await Assert.ThrowsAsync<SqliteException>(() =>
            _db.ExecuteAsync("UPDATE Tasks SET ProjectId = 2 WHERE Id = @subtask", new { subtask }));

        Assert.Contains("same project", error.Message);
    }

    [Theory]
    [InlineData(2L)]
    [InlineData(null)]
    public async Task MovingTask_MovesItsSubtasks(long? newProject)
    {
        var task = await AddTaskAsync(1);
        var subtask = await AddTaskAsync(1, task);

        await _db.ExecuteAsync("UPDATE Tasks SET ProjectId = @newProject WHERE Id = @task", new { newProject, task });

        Assert.Equal(newProject, await ProjectOfAsync(subtask));
    }

    [Fact]
    public async Task DeletingTask_DeletesItsSubtasks()
    {
        var task = await AddTaskAsync(1);
        await AddTaskAsync(1, task);
        await AddTaskAsync(1, task);
        var other = await AddTaskAsync(1);

        await _db.ExecuteAsync("DELETE FROM Tasks WHERE Id = @task", new { task });

        Assert.Equal([other], await _db.QueryAsync<long>("SELECT Id FROM Tasks"));
    }

    [Fact]
    public async Task DeletingProject_WithTasks_IsRejected()
    {
        await AddTaskAsync(1);

        await Assert.ThrowsAsync<SqliteException>(() => _db.ExecuteAsync("DELETE FROM Projects WHERE Id = 1"));
    }
}
