using Dapper;
using TaskDoc.Api.Data;

namespace TaskDoc.Api.Projects;

public sealed class ProjectRepository(IDbConnectionFactory connections)
{
    private const string Select = """
        SELECT p.Id, p.Name, p.Description, p.IsArchived, p.CreatedById, u.DisplayName AS CreatedByName,
               p.CreatedAt, p.UpdatedAt
        FROM Projects p
        JOIN Users u ON u.Id = p.CreatedById
        """;

    public async Task<ProjectRecord?> FindByIdAsync(long id, CancellationToken ct)
    {
        await using var db = await connections.OpenAsync(ct);
        return await db.QuerySingleOrDefaultAsync<ProjectRecord>(new CommandDefinition(
            $"{Select} WHERE p.Id = @id", new { id }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ProjectRecord>> ListAsync(CancellationToken ct)
    {
        await using var db = await connections.OpenAsync(ct);
        var rows = await db.QueryAsync<ProjectRecord>(new CommandDefinition(
            $"{Select} ORDER BY p.Name, p.Id", cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<long> InsertAsync(
        string name, string? description, long createdById, DateTimeOffset now, CancellationToken ct)
    {
        await using var db = await connections.OpenAsync(ct);
        return await db.ExecuteScalarAsync<long>(new CommandDefinition("""
            INSERT INTO Projects (Name, Description, CreatedById, CreatedAt, UpdatedAt)
            VALUES (@name, @description, @createdById, @now, @now)
            RETURNING Id
            """,
            new { name, description, createdById, now }, cancellationToken: ct));
    }
}
