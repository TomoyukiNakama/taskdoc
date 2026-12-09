using TaskDoc.Contracts.Projects;

namespace TaskDoc.Client.ViewModels;

/// <summary>One line of the project list, with display-ready text.</summary>
public sealed class ProjectRow(ProjectDto project)
{
    public ProjectDto Project { get; } = project;

    public long Id => Project.Id;

    public string Name => Project.Name;

    /// <summary>The description on one line (the list shows a single line per project).</summary>
    public string DescriptionLine { get; } =
        string.Join(' ', (project.Description ?? "").Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries));

    public string CreatedByName => Project.CreatedByName;

    public string CreatedAtLabel => Project.CreatedAt.ToLocalTime().ToString("yyyy/MM/dd HH:mm");
}
