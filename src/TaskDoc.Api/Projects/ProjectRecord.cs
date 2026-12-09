using TaskDoc.Contracts.Projects;

namespace TaskDoc.Api.Projects;

/// <summary>A row of the Projects table, with the creator's display name from Users.</summary>
public sealed class ProjectRecord
{
    public long Id { get; init; }
    public string Name { get; init; } = "";
    public string? Description { get; init; }
    public bool IsArchived { get; init; }
    public long CreatedById { get; init; }
    public string CreatedByName { get; init; } = "";
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }

    public ProjectDto ToDto() => new(Id, Name, Description, IsArchived, CreatedById, CreatedByName, CreatedAt, UpdatedAt);
}
