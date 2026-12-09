namespace TaskDoc.Contracts.Projects;

/// <summary>A project as returned by the API.</summary>
/// <param name="CreatedByName">Display name of the user who created it.</param>
public sealed record ProjectDto(
    long Id,
    string Name,
    string? Description,
    bool IsArchived,
    long CreatedById,
    string CreatedByName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

/// <summary>Creates a project. The signed-in user becomes its creator.</summary>
public sealed record CreateProjectRequest(string Name, string? Description);
